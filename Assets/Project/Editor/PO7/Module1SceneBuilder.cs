using System.Collections.Generic;
using System.IO;
using System.Linq;
using BigDreamLab.LocalizationSystem;
using Kraken;
using TaskSystem;
using TMPro;
using UnityEditor;
using UnityEditor.Localization;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

namespace BigDreamLab.PO7
{
    /// <summary>
    /// Собирает сцену-действие модуля 1 «Подготовка к полевым работам» (ПО 7) по сценарию заказчика.
    /// Меню: Custom Tools → PO7 → Build Module 1 (Preparation).
    /// Предметы, которых нет в проекте (жилет, планшет с ТЗ, дневник и т.п.), ставятся заглушками «[ЗАГЛУШКА]».
    /// Расстановку по окружению, модели и озвучку нужно доделать вручную — см. Docs/PO7/Module1.md.
    /// </summary>
    public static class Module1SceneBuilder
    {
        private const string TemplateScene = "Assets/Project/Scenes/Acts/Module3/1 Introductory briefing.unity";
        private const string TargetFolder = "Assets/Project/Scenes/Acts/PO7";
        private const string TargetScene = TargetFolder + "/M1 Preparation.unity";
        private const string ScenarioFolder = "Assets/Project/Scenarios/PO7";
        private const string EnvironmentScene = "Assets/Project/Scenes/Environments/Office.unity"; // журнал из шаблона стоит на столе офиса
        private const string Devices = "Assets/Project/Prefabs/Devices/";
        private const string GazePrefab = "Assets/Project/Prefabs/UI/GazeProgress.prefab";
        private const string TextTable = "TextLocalization";
        private const string PlaceholderPrefix = "[ЗАГЛУШКА] ";

        private static StringTableCollection _texts;
        private static Transform _tasks;
        private static Transform _props;
        private static Transform _plates;
        private static TMP_FontAsset _font;
        private static readonly List<string> Warnings = new List<string>();

        [MenuItem("Custom Tools/PO7/Build Module 1 (Preparation)")]
        public static void Build()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

            if (File.Exists(TargetScene) && !EditorUtility.DisplayDialog("ПО 7 · Модуль 1",
                    $"Сцена {TargetScene} уже существует.\nПересобрать её заново? Ручные правки в ней пропадут.",
                    "Пересобрать", "Отмена"))
                return;

            Warnings.Clear();
            _texts = LocalizationEditorSettings.GetStringTableCollection(TextTable);
            if (_texts == null)
            {
                Debug.LogError($"[PO7] Не найдена таблица локализации {TextTable}");
                return;
            }

            EnsureFolder(TargetFolder);
            EnsureFolder(ScenarioFolder);

            if (File.Exists(TargetScene)) AssetDatabase.DeleteAsset(TargetScene);
            if (!AssetDatabase.CopyAsset(TemplateScene, TargetScene))
            {
                Debug.LogError($"[PO7] Не удалось скопировать шаблон {TemplateScene}");
                return;
            }

            var scene = EditorSceneManager.OpenScene(TargetScene, OpenSceneMode.Single);
            BuildScene(scene);

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);

            CreateScenarioAsset();
            AddToBuildSettings(TargetScene);
            AssetDatabase.SaveAssets();

            var report = Warnings.Count == 0 ? "без предупреждений" : "предупреждения:\n- " + string.Join("\n- ", Warnings);
            Debug.Log($"[PO7] Модуль 1 собран: {TargetScene}; {report}");
        }

        /// <summary>Открывает окружение и сцену модуля так же, как их грузит игра, — нажмите Play.</summary>
        [MenuItem("Custom Tools/PO7/Open Module 1 for testing")]
        public static void OpenForTesting()
        {
            if (!File.Exists(TargetScene))
            {
                EditorUtility.DisplayDialog("ПО 7 · Модуль 1", "Сцены модуля ещё нет. Сначала запустите Custom Tools → PO7 → Build Module 1 (Preparation).", "OK");
                return;
            }

            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

            EditorSceneManager.OpenScene(EnvironmentScene, OpenSceneMode.Single);
            var action = EditorSceneManager.OpenScene(TargetScene, OpenSceneMode.Additive);
            SceneManager.SetActiveScene(action);
        }

        // ------------------------------------------------------------------ сцена

        private static void BuildScene(Scene scene)
        {
            var taskSystem = Object.FindFirstObjectByType<global::TaskSystem.TaskSystem>(FindObjectsInactive.Include);
            if (!taskSystem)
            {
                Warn("В шаблоне не найден TaskSystem");
                return;
            }

            // Из шаблона оставляем подпись журнала (Sign) и финальную кнопку (End), остальное удаляем
            var templateTasks = Object.FindObjectsByType<MonoBehaviourTask>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            var sign = templateTasks.OfType<MarkerDrawTask>().FirstOrDefault();
            var end = templateTasks.FirstOrDefault(t => t.gameObject.name == "End");
            foreach (var task in templateTasks)
            {
                if (task == sign || task == end) continue;
                if (task.gameObject.name != "Rules" && task.gameObject.name != "Wait (1)") continue;
                if (PrefabUtility.IsPartOfPrefabInstance(task.gameObject)) continue;
                Object.DestroyImmediate(task.gameObject);
            }

            var cam = Camera.main ? Camera.main.transform : null;
            if (!cam) Warn("Не найдена Main Camera — зоны и крепления на теле не созданы");

            var player = cam ? cam.root : null;
            var origin = player ? player.position : Vector3.zero;
            var forward = player ? Flat(player.forward) : Vector3.forward;
            var right = Vector3.Cross(Vector3.up, forward);
            var floor = origin.y;

            var root = new GameObject("PO7 Module 1").transform;
            _tasks = Child(root, "Tasks");
            _props = Child(root, "Props");
            _plates = Child(root, "Plates");
            var zones = Child(root, "Zones");
            _font = Object.FindObjectsByType<TextMeshProUGUI>(FindObjectsInactive.Include, FindObjectsSortMode.None)
                .Select(t => t.font).FirstOrDefault(f => f);

            // --- Мебель-заглушки: стеллаж СИЗ справа, стол со снаряжением слева
            var rackPos = origin + right * 1.8f + forward * 0.5f;
            var kitPos = origin - right * 1.8f + forward * 0.5f;
            Box("Стеллаж СИЗ", rackPos + Vector3.up * 1.0f, new Vector3(1.4f, 0.04f, 0.45f), forward, root);
            Box("Стол со снаряжением", kitPos + Vector3.up * 0.8f, new Vector3(2.6f, 0.04f, 0.8f), forward, root);
            var rackTop = rackPos + Vector3.up * 1.08f;
            var kitTop = kitPos + Vector3.up * 0.88f;
            Vector3 RackSlot(int i) => rackTop + forward * ((i - 1.5f) * 0.32f);
            Vector3 KitSlot(int row, int col) => kitTop + forward * ((col - 2.5f) * 0.38f) + right * ((row - 1f) * 0.25f);

            // --- Предметы
            var vest = Placeholder("Сигнальный жилет", PrimitiveType.Cube, new Vector3(0.35f, 0.05f, 0.3f), RackSlot(0), new Color(1f, 0.55f, 0.1f));
            var boots = Prefab("Assets/Project/Import/9 Shoes/Shose.prefab", RackSlot(1));
            var fieldBag = Placeholder("Полевая сумка", PrimitiveType.Cube, new Vector3(0.35f, 0.25f, 0.12f), RackSlot(2), new Color(0.45f, 0.4f, 0.25f));
            var helmet = Prefab(Devices + "Helmet.prefab", RackSlot(3));

            var mapTablet = Placeholder("Планшет с картой и ТЗ", PrimitiveType.Cube, new Vector3(0.3f, 0.015f, 0.4f), KitSlot(0, 0), new Color(0.85f, 0.85f, 0.75f));
            var hammer = Prefab(Devices + "Hammer.prefab", KitSlot(0, 1));
            var compass = Prefab(Devices + "Compass/Compass.prefab", KitSlot(0, 2));
            var diary = Placeholder("Полевой дневник", PrimitiveType.Cube, new Vector3(0.15f, 0.02f, 0.21f), KitSlot(0, 3), new Color(0.2f, 0.3f, 0.5f));
            var tape = Prefab(Devices + "Measure tape.prefab", KitSlot(1, 0));
            var lens = Prefab(Devices + "Lens/Lens.prefab", KitSlot(1, 1));
            var sampleBags = Placeholder("Белые тканевые мешочки", PrimitiveType.Cube, new Vector3(0.18f, 0.03f, 0.25f), KitSlot(1, 2), Color.white);
            var markerKit = Placeholder("Маркер, этикетки и бирки", PrimitiveType.Cube, new Vector3(0.12f, 0.03f, 0.08f), KitSlot(1, 3), new Color(0.15f, 0.15f, 0.15f));
            var cameraDevice = Prefab(Devices + "Camera/Camera.prefab", KitSlot(1, 4));
            var xrf = Prefab(Devices + "XRF.prefab", KitSlot(2, 0));
            var standard = Placeholder("Калибровочный эталон", PrimitiveType.Cylinder, new Vector3(0.05f, 0.006f, 0.05f), KitSlot(2, 1), new Color(0.8f, 0.8f, 0.85f));
            var gps = Prefab(Devices + "GPS(new).prefab", KitSlot(2, 3));
            var radio = Prefab(Devices + "Walkie-talkie.prefab", KitSlot(2, 5));

            // Полевая сумка: компонент Bag + слоты (предметы «уходят» внутрь)
            var bag = SetupFieldBag(fieldBag, 12);

            // Эталон для XRF
            var researchable = standard.AddComponent<Researchable>();
            researchable.ByXRF = true;
            researchable.AdmixturesPreset = CreateCalibrationPreset();

            // Питание приборов
            var xrfPower = AddPower(xrf, 2f);
            if (xrf && xrf.GetComponentInChildren<XRF>(true) is XRF xrfComponent) Set(xrfComponent, "power", xrfPower);
            var gpsPower = AddPower(gps, 4f);

            // --- Тело игрока: щуп для зон, якорь сумки, крепления на пояс и жилет
            Collider bodyProbe = null;
            Transform hipAnchor = null;
            XRSocketInteractor beltSocket = null, chestSocket = null;
            TriggerZoneTask headZone = null;
            if (cam)
            {
                bodyProbe = CreateBodyProbe(cam);
                hipAnchor = BodyPoint("Якорь сумки (бедро)", cam, forward * 0.1f + right * 0.25f + Vector3.down * 0.7f, root).transform;
                beltSocket = Socket("Крепление GPS (пояс)", cam, forward * 0.15f - right * 0.22f + Vector3.down * 0.65f, root);
                chestSocket = Socket("Крепление рации (жилет)", cam, forward * 0.22f - right * 0.1f + Vector3.down * 0.3f, root);
                headZone = HeadZone(cam, helmet);
            }

            var tableZonePos = Object.FindFirstObjectByType<Whiteboard>(FindObjectsInactive.Include) is Whiteboard log
                ? log.transform.position
                : origin + forward * 1.2f;
            var tableZone = Zone("Зона — стол с журналом", new Vector3(tableZonePos.x, floor + 1f, tableZonePos.z), zones, bodyProbe);
            var rackZone = Zone("Зона — стеллаж СИЗ", rackPos + Vector3.up, zones, bodyProbe);

            // --- Плашки и «глаз»
            var helmetPlate = Plate("каска", helmet, "M1 S2 Plate");
            var mapPlate = Plate("ТЗ", mapTablet, "M1 S3 Plate");
            var xrfPlate = Plate("XRF", xrf, "M1 S5 Plate");
            var gpsPlate = Plate("GPS", gps, "M1 S6 Plate");
            var radioPlate = Plate("рация", radio, "M1 S7 Plate");

            // ================================================================ цепочка задач
            var tasks = new List<MonoBehaviourTask>();

            // Шаг 1. Инструктаж
            tasks.Add(Task<VoiceLineTask>("1.1 Приветствие", "M1 S1 Hello", "M1 S1 Header"));
            tasks.Add(AddTaskTo(tableZone, "M1 S1 Go table", "M1 S1 Header"));
            if (sign)
            {
                SetTexts(sign, "M1 S1 Sign log", "M1 S1 Header");
                sign.gameObject.name = "1.3 Подпись журнала";
                sign.transform.SetParent(_tasks, true);
                tasks.Add(sign);
            }
            else Warn("В шаблоне нет задачи подписи журнала (MarkerDrawTask)");

            // Шаг 2. СИЗ
            var goRack = AddTaskTo(rackZone, "M1 S2 Go rack", "M1 S2 Header");
            if (Object.FindFirstObjectByType<Whiteboard>(FindObjectsInactive.Include) is Whiteboard journal)
                Activatables(goRack, GreenMark(journal.gameObject)); // журнал подписан — подсвечиваем зелёным
            tasks.Add(goRack);

            var wear = Task<MultipleTask>("2.2 Жилет и спецобувь", "M1 S2 Vest boots", "M1 S2 Header");
            var wearVest = GrabTask("Надеть жилет", vest, parent: wear.transform);
            HideOnComplete(wearVest, vest);
            var wearBoots = GrabTask("Надеть спецобувь", boots, parent: wear.transform);
            HideOnComplete(wearBoots, boots);
            SetArray(wear, "_subTasks", new Object[] { wearVest, wearBoots });
            tasks.Add(wear);

            var takeBag = GrabTask("2.3 Взять полевую сумку", fieldBag, "M1 S2 Field bag", "M1 S2 Header");
            if (hipAnchor) Activatables(takeBag, AttachTo(fieldBag, hipAnchor));
            tasks.Add(takeBag);

            tasks.Add(GrabTask("2.4 Взять каску", helmet, "M1 S2 Helmet", "M1 S2 Header"));
            tasks.Add(GazeTask("2.5 Осмотреть каркас каски", helmet, "M1 S2 Inspect helmet", "M1 S2 Header"));
            tasks.Add(PlateTask("2.6 Плашка: каска годна", helmetPlate));
            if (headZone)
            {
                HideOnComplete(headZone, helmet);
                tasks.Add(headZone);
            }

            // Шаг 3. ТЗ и карта
            tasks.Add(GrabTask("3.1 Взять ТЗ и карту", mapTablet, "M1 S3 Take docs", "M1 S3 Header"));
            tasks.Add(GazeTask("3.2 Изучить точки отбора", mapTablet, "M1 S3 Study docs", "M1 S3 Header"));
            tasks.Add(PlateTask("3.3 Плашка: ТЗ №45", mapPlate));
            tasks.Add(BagTask("3.4 Документы в сумку", bag, null, null, mapTablet));

            // Шаг 4. Снаряжение
            tasks.Add(Task<VoiceLineTask>("4.1 Соберите сумку", "M1 S4 Pack bag", "M1 S4 Header"));
            tasks.Add(BagTask("4.2 Молоток, компас, дневник", bag, "M1 S4 Hammer compass diary", "M1 S4 Header", hammer, compass, diary));
            tasks.Add(BagTask("4.3 Снаряжение для маршрута", bag, "M1 S4 Route kit", "M1 S4 Header", tape, lens, sampleBags, markerKit, cameraDevice));

            // Шаг 5. XRF
            tasks.Add(PowerTask("5.1 Включить анализатор", xrfPower, DeviceReadyTask.WaitMode.PoweredOn, "M1 S5 Analyzer on", "M1 S5 Header", xrf));
            tasks.Add(GrabTask("5.2 Взять эталон", standard, "M1 S5 Calibration sample", "M1 S5 Header"));
            var scan = Task<XRFTask>("5.3 Тестовый замер", "M1 S5 Test scan", "M1 S5 Header");
            if (xrf) Set(scan, "device", xrf.GetComponentInChildren<XRF>(true));
            Set(scan, "target", researchable);
            tasks.Add(scan);
            tasks.Add(GazeTask("5.4 Проверить дисплей", xrf, "M1 S5 Check display", "M1 S5 Header"));
            tasks.Add(PlateTask("5.5 Плашка: калибровка", xrfPlate));

            // Шаг 6. GPS
            tasks.Add(PowerTask("6.1 Включить GPS", gpsPower, DeviceReadyTask.WaitMode.PoweredOn, "M1 S6 GPS on", "M1 S6 Header", gps));
            tasks.Add(PowerTask("6.2 Захват спутников", gpsPower, DeviceReadyTask.WaitMode.Ready, "M1 S6 Satellites", "M1 S6 Header"));
            tasks.Add(GazeTask("6.3 Посмотреть на экран GPS", gps, null, null));
            tasks.Add(PlateTask("6.4 Плашка: спутники найдены", gpsPlate));
            tasks.Add(Task<VoiceLineTask>("6.5 Без навигации нельзя", "M1 S6 No navigation", "M1 S6 Header"));
            if (beltSocket) tasks.Add(SocketTaskFor("6.6 GPS на пояс", beltSocket, "M1 S6 Belt", "M1 S6 Header"));

            // Шаг 7. Рация
            var call = Task<WalkieTalkieTask>("7.1 Вызов базы", "M1 S7 Radio call", "M1 S7 Header");
            if (radio) Set(call, "walkieTalkie", radio.GetComponentInChildren<WalkieTalkie>(true));
            SetFloat(call, "duration", 1.5f);
            Activatables(call, Highlight(radio));
            tasks.Add(call);
            tasks.Add(Task<VoiceLineTask>("7.2 Ответ базы", "M1 S7 Base reply", "M1 S7 Header"));
            tasks.Add(PlateTask("7.3 Плашка: связь подтверждена", radioPlate));
            if (chestSocket) tasks.Add(SocketTaskFor("7.4 Рация на жилет", chestSocket, "M1 S7 Chest mount", "M1 S7 Header"));

            tasks.Add(Task<VoiceLineTask>("8 Подготовка завершена", "M1 Final", "M1 Title"));
            if (end) tasks.Add(end);

            SetArray(taskSystem, "<Tasks>k__BackingField", tasks.Cast<Object>().ToArray());
            taskSystem.SetupAudioData();
            Selection.activeGameObject = root.gameObject;
        }

        // ------------------------------------------------------------------ задачи

        private static T Task<T>(string name, string descKey, string headerKey, Transform parent = null) where T : MonoBehaviourTask
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent ? parent : _tasks, false);
            var task = go.AddComponent<T>();
            SetTexts(task, descKey, headerKey);
            return task;
        }

        private static TriggerZoneTask AddTaskTo(TriggerZoneTask zone, string descKey, string headerKey)
        {
            SetTexts(zone, descKey, headerKey);
            return zone;
        }

        private static InteractableTask GrabTask(string name, GameObject item, string descKey = null, string headerKey = null, Transform parent = null)
        {
            var task = Task<InteractableTask>(name, descKey, headerKey, parent);
            Set(task, "_interactable", Interactable(item));
            SetEnum(task, "_mode", (int)InteractableTaskMode.SelectEnter);
            Activatables(task, Highlight(item));
            return task;
        }

        private static GazeInspectTask GazeTask(string name, GameObject target, string descKey, string headerKey)
        {
            var task = Task<GazeInspectTask>(name, descKey, headerKey);
            var interactable = Interactable(target);
            if (!interactable)
            {
                Warn($"{name}: у объекта нет XR-интерактива для «глаза»");
                return task;
            }

            interactable.allowGazeInteraction = true;
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(GazePrefab);
            var gaze = (GameObject)PrefabUtility.InstantiatePrefab(prefab, interactable.gameObject.scene);
            gaze.transform.SetParent(interactable.transform, false);
            gaze.transform.localPosition = Vector3.up * 0.15f;
            var progress = gaze.GetComponentInChildren<GazeInteractionProgress>(true);
            if (progress) Set(progress, "interactable", interactable);
            else Warn($"{name}: в префабе GazeProgress нет GazeInteractionProgress");
            gaze.SetActive(false);

            Set(task, "_progress", progress);
            Set(task, "_gazeIndicator", gaze);
            return task;
        }

        private static ShowInfoPlateTask PlateTask(string name, InfoPlate plate)
        {
            var task = Task<ShowInfoPlateTask>(name, null, null);
            Set(task, "_plate", plate);
            SetFloat(task, "_duration", 4f);
            return task;
        }

        private static BagItemsTask BagTask(string name, Bag bag, string descKey, string headerKey, params GameObject[] items)
        {
            var task = Task<BagItemsTask>(name, descKey, headerKey);
            Set(task, "_bag", bag);
            var takeables = items.Where(i => i).Select(i => (Object)EnsureTakeable(i)).Where(t => t).ToArray();
            SetArray(task, "_items", takeables);
            Activatables(task, items.Select(Highlight).ToArray());
            return task;
        }

        private static DeviceReadyTask PowerTask(string name, PoweredDevice device, DeviceReadyTask.WaitMode mode, string descKey, string headerKey, GameObject highlight = null)
        {
            var task = Task<DeviceReadyTask>(name, descKey, headerKey);
            Set(task, "_device", device);
            SetEnum(task, "_waitFor", (int)mode);
            if (highlight) Activatables(task, Highlight(highlight));
            return task;
        }

        private static SocketTask SocketTaskFor(string name, XRSocketInteractor socket, string descKey, string headerKey)
        {
            var task = Task<SocketTask>(name, descKey, headerKey);
            Set(task, "socket", socket);
            SetEnum(task, "disablingType", (int)DisablingType.Layers);
            return task;
        }

        private static void SetTexts(MonoBehaviourTask task, string descKey, string headerKey)
        {
            var so = new SerializedObject(task);
            if (descKey != null) SetLocalized(so.FindProperty("<Data>k__BackingField.<Description>k__BackingField"), descKey);
            if (headerKey != null) SetLocalized(so.FindProperty("<Data>k__BackingField.<Header>k__BackingField"), headerKey);
            so.ApplyModifiedPropertiesWithoutUndo();
            task.Data.SetAudio();
        }

        // ------------------------------------------------------------------ активаторы

        private static ActivatableOutline Highlight(GameObject item)
        {
            if (!item) return null;

            var outline = item.GetComponentInChildren<Outline>(true);
            if (!outline)
            {
                outline = item.AddComponent<Outline>();
                outline.enabled = false;
            }

            var activatable = outline.GetComponent<ActivatableOutline>();
            if (!activatable)
            {
                activatable = outline.gameObject.AddComponent<ActivatableOutline>();
                Set(activatable, "outline", outline);
            }

            return activatable;
        }

        private static ActivatableOutlineColor GreenMark(GameObject item)
        {
            var outline = item.GetComponentInChildren<Outline>(true);
            if (!outline)
            {
                outline = item.AddComponent<Outline>();
                outline.enabled = false;
            }

            var mark = outline.gameObject.AddComponent<ActivatableOutlineColor>();
            Set(mark, "_outline", outline);
            return mark;
        }

        private static void HideOnComplete(MonoBehaviourTask task, GameObject target)
        {
            if (!target) return;

            var objects = task.gameObject.AddComponent<ActivatableObjects>();
            var so = new SerializedObject(objects);
            var array = so.FindProperty("_targetComponents");
            array.arraySize = 1;
            var element = array.GetArrayElementAtIndex(0);
            element.FindPropertyRelative("<component>k__BackingField").objectReferenceValue = target;
            element.FindPropertyRelative("<OnActivate>k__BackingField").enumValueIndex = 0; // None
            element.FindPropertyRelative("<OnDeactivate>k__BackingField").enumValueIndex = 2; // Disable
            so.ApplyModifiedPropertiesWithoutUndo();
            Activatables(task, objects);
        }

        private static AttachToAnchorActivatable AttachTo(GameObject item, Transform anchor)
        {
            var attach = item.AddComponent<AttachToAnchorActivatable>();
            Set(attach, "_interactable", Interactable(item));
            Set(attach, "_anchor", anchor);
            return attach;
        }

        private static void Activatables(MonoBehaviourTask task, params ActivatableMonoBehaviour[] items)
        {
            var so = new SerializedObject(task);
            var list = so.FindProperty("_activatables");
            foreach (var item in items.Where(i => i))
            {
                list.arraySize++;
                list.GetArrayElementAtIndex(list.arraySize - 1).objectReferenceValue = item;
            }

            so.ApplyModifiedPropertiesWithoutUndo();
        }

        // ------------------------------------------------------------------ предметы

        private static GameObject Prefab(string path, Vector3 position)
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (!prefab)
            {
                Warn($"Нет префаба {path}");
                return null;
            }

            var go = (GameObject)PrefabUtility.InstantiatePrefab(prefab, _props.gameObject.scene);
            go.transform.SetParent(_props, true);
            go.transform.position = position;

            // Префабы приборов «носятся на теле» (Equipment тянет их к камере) — на столе это отключаем
            foreach (var equipment in go.GetComponentsInChildren<Equipment>(true))
                equipment.enabled = false;

            return go;
        }

        private static GameObject Placeholder(string name, PrimitiveType type, Vector3 size, Vector3 position, Color color)
        {
            var go = GameObject.CreatePrimitive(type);
            go.name = PlaceholderPrefix + name;
            go.transform.SetParent(_props, true);
            go.transform.position = position + Vector3.up * size.y * 0.5f;
            go.transform.localScale = size;

            var renderer = go.GetComponent<Renderer>();
            renderer.sharedMaterial = new Material(renderer.sharedMaterial) { color = color, name = name };

            go.AddComponent<Rigidbody>().mass = 0.5f;
            var grab = go.AddComponent<XRGrabInteractable>();
            grab.useDynamicAttach = true;

            var outline = go.AddComponent<Outline>();
            outline.enabled = false;
            return go;
        }

        private static Bag SetupFieldBag(GameObject fieldBag, int slots)
        {
            var bag = fieldBag.AddComponent<Bag>();
            Set(bag, "<Interactable>k__BackingField", Interactable(fieldBag));

            // Широкая триггер-зона над сумкой: предмет, опущенный в неё, забирается внутрь
            var mouth = new GameObject("Горловина (триггер)");
            mouth.transform.SetParent(fieldBag.transform, false);
            var trigger = mouth.AddComponent<BoxCollider>();
            trigger.isTrigger = true;
            trigger.size = new Vector3(1.6f, 1.6f, 3f);

            var slotTransforms = new Object[slots];
            for (int i = 0; i < slots; i++)
            {
                var slot = new GameObject($"Слот {i + 1}").transform;
                slot.SetParent(fieldBag.transform, false);
                slot.localPosition = new Vector3(0f, 0f, 0f);
                slot.localScale = Vector3.one * 0.01f; // предмет «уходит» в сумку; визуальные слоты — после модели сумки
                slotTransforms[i] = slot;
            }

            SetArray(bag, "models", slotTransforms);
            return bag;
        }

        private static Takeable EnsureTakeable(GameObject item)
        {
            var interactable = Interactable(item);
            var owner = interactable ? interactable.gameObject : item;
            var takeable = owner.GetComponent<Takeable>();
            if (takeable) return takeable;

            takeable = owner.AddComponent<Takeable>();
            Set(takeable, "interactable", interactable);
            Set(takeable, "outline", owner.GetComponentInChildren<Outline>(true));
            Set(takeable, "rgb", owner.GetComponent<Rigidbody>());
            SetArray(takeable, "colliders", owner.GetComponentsInChildren<Collider>(true).Where(c => !c.isTrigger).Cast<Object>().ToArray());
            return takeable;
        }

        private static PoweredDevice AddPower(GameObject device, float bootDuration)
        {
            var interactable = Interactable(device);
            if (!interactable)
            {
                Warn($"{(device ? device.name : "прибор")}: нет XR-интерактива для кнопки питания");
                return null;
            }

            var power = interactable.gameObject.AddComponent<PoweredDevice>();
            Set(power, "interactable", interactable);
            SetFloat(power, "_bootDuration", bootDuration);
            return power;
        }

        private static AdmixturesPreset CreateCalibrationPreset()
        {
            var path = ScenarioFolder + "/Calibration standard (XRF).asset";
            var preset = AssetDatabase.LoadAssetAtPath<AdmixturesPreset>(path);
            if (!preset)
            {
                preset = ScriptableObject.CreateInstance<AdmixturesPreset>();
                AssetDatabase.CreateAsset(preset, path);
            }

            var so = new SerializedObject(preset);
            var array = so.FindProperty("<Admixtures>k__BackingField");
            array.arraySize = 2;
            SetAdmixture(array.GetArrayElementAtIndex(0), "Ag", 92.5f);
            SetAdmixture(array.GetArrayElementAtIndex(1), "Cu", 7.5f);
            so.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(preset);
            return preset;
        }

        private static void SetAdmixture(SerializedProperty element, string elementName, float percent)
        {
            element.FindPropertyRelative("<Name>k__BackingField").stringValue = elementName;
            element.FindPropertyRelative("<Percent>k__BackingField").floatValue = percent;
        }

        // ------------------------------------------------------------------ тело игрока и зоны

        private static Collider CreateBodyProbe(Transform cam)
        {
            var probe = new GameObject("Щуп тела (для зон)");
            probe.transform.SetParent(cam, false);
            probe.transform.localPosition = Vector3.down * 0.3f;
            probe.layer = 2; // Ignore Raycast
            var body = probe.AddComponent<Rigidbody>();
            body.isKinematic = true;
            body.useGravity = false;
            var collider = probe.AddComponent<SphereCollider>();
            collider.isTrigger = true;
            collider.radius = 0.2f;
            return collider;
        }

        private static GameObject BodyPoint(string name, Transform cam, Vector3 offset, Transform parent)
        {
            var point = new GameObject(name);
            point.transform.SetParent(parent, false);
            point.transform.position = cam.position + offset;
            point.transform.rotation = Quaternion.LookRotation(Flat(cam.forward));
            var equipment = point.AddComponent<Equipment>(); // следует за игроком
            Set(equipment, "cameraTr", cam);
            return point;
        }

        private static XRSocketInteractor Socket(string name, Transform cam, Vector3 offset, Transform parent)
        {
            var point = BodyPoint(name, cam, offset, parent);
            var collider = point.AddComponent<SphereCollider>();
            collider.isTrigger = true;
            collider.radius = 0.12f;
            collider.enabled = false; // включает SocketTask
            var socket = point.AddComponent<XRSocketInteractor>();
            socket.enabled = false;
            return socket;
        }

        private static TriggerZoneTask HeadZone(Transform cam, GameObject helmet)
        {
            var zone = new GameObject("2.7 Надеть каску (зона головы)");
            zone.transform.SetParent(cam, false);
            // Над головой, чтобы не срабатывать, пока каску осматривают перед лицом
            zone.transform.localPosition = Vector3.up * 0.15f;
            var collider = zone.AddComponent<SphereCollider>();
            collider.isTrigger = true;
            collider.radius = 0.12f;
            var task = zone.AddComponent<TriggerZoneTask>();
            if (helmet)
                SetArray(task, "_expectedColliders", helmet.GetComponentsInChildren<Collider>(true).Cast<Object>().ToArray());
            return task;
        }

        private static TriggerZoneTask Zone(string name, Vector3 center, Transform parent, Collider bodyProbe)
        {
            var zone = new GameObject(name);
            zone.transform.SetParent(parent, false);
            zone.transform.position = center;
            var collider = zone.AddComponent<BoxCollider>();
            collider.isTrigger = true;
            collider.size = new Vector3(1.8f, 2f, 1.8f);
            var task = zone.AddComponent<TriggerZoneTask>();
            if (bodyProbe) SetArray(task, "_expectedColliders", new Object[] { bodyProbe });
            SetBool(task, "_completeIfAlreadyInside", true); // игрок может стартовать уже у стола
            return task;
        }

        // ------------------------------------------------------------------ плашки

        private static InfoPlate Plate(string name, GameObject anchor, string textKey)
        {
            var go = new GameObject("Плашка — " + name, typeof(RectTransform));
            go.transform.SetParent(_plates, false);
            var canvas = go.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.WorldSpace;
            ((RectTransform)go.transform).sizeDelta = new Vector2(700f, 200f);
            if (anchor) go.transform.position = anchor.transform.position + Vector3.up * 0.3f;
            go.transform.localScale = Vector3.zero;

            var background = UIChild("Фон", go.transform, 0f);
            background.AddComponent<UnityEngine.UI.Image>().color = new Color(0.04f, 0.22f, 0.11f, 0.92f);
            var border = background.AddComponent<UnityEngine.UI.Outline>();
            border.effectColor = new Color(0.3f, 0.95f, 0.45f);
            border.effectDistance = new Vector2(4f, -4f);

            var textGo = UIChild("Текст", go.transform, 24f);
            var text = textGo.AddComponent<TextMeshProUGUI>();
            if (_font) text.font = _font;
            text.fontSize = 40f;
            text.color = new Color(0.45f, 1f, 0.55f);
            text.alignment = TextAlignmentOptions.Center;
            text.text = textKey;

            var localizable = textGo.AddComponent<LocalizableText>();
            Set(localizable, "display", text);
            var so = new SerializedObject(localizable);
            SetLocalized(so.FindProperty("<LocalizedString>k__BackingField"), textKey);
            so.ApplyModifiedPropertiesWithoutUndo();

            var popup = go.AddComponent<Popup>();
            SetFloat(popup, "_hidenScale", 0f);
            SetFloat(popup, "_shownScale", 0.001f);
            SetFloat(popup, "<ScaleChangingDuration>k__BackingField", 0.35f);

            var plate = go.AddComponent<InfoPlate>();
            Set(plate, "_popup", popup);
            Set(plate, "_text", localizable);
            Set(plate, "_anchor", anchor ? anchor.transform : null);
            return plate;
        }

        private static GameObject UIChild(string name, Transform parent, float padding)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            var rect = (RectTransform)go.transform;
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = new Vector2(padding, padding);
            rect.offsetMax = new Vector2(-padding, -padding);
            return go;
        }

        // ------------------------------------------------------------------ ассеты

        private static void CreateScenarioAsset()
        {
            var path = ScenarioFolder + "/M1 Preparation.asset";
            var scenario = AssetDatabase.LoadAssetAtPath<Scenario>(path);
            if (!scenario)
            {
                scenario = ScriptableObject.CreateInstance<Scenario>();
                AssetDatabase.CreateAsset(scenario, path);
            }

            var so = new SerializedObject(scenario);
            so.FindProperty("<Environment>k__BackingField").objectReferenceValue = AssetDatabase.LoadAssetAtPath<SceneAsset>(EnvironmentScene);
            so.FindProperty("<Action>k__BackingField").objectReferenceValue = AssetDatabase.LoadAssetAtPath<SceneAsset>(TargetScene);
            so.FindProperty("<EnvironmentName>k__BackingField").stringValue = Path.GetFileNameWithoutExtension(EnvironmentScene);
            so.FindProperty("<ActiontName>k__BackingField").stringValue = Path.GetFileNameWithoutExtension(TargetScene);
            so.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(scenario);
        }

        private static void AddToBuildSettings(string scenePath)
        {
            var scenes = EditorBuildSettings.scenes.ToList();
            if (scenes.Any(s => s.path == scenePath)) return;
            scenes.Add(new EditorBuildSettingsScene(scenePath, true));
            EditorBuildSettings.scenes = scenes.ToArray();
        }

        // ------------------------------------------------------------------ утилиты

        private static XRBaseInteractable Interactable(GameObject go) =>
            go ? go.GetComponentInChildren<XRBaseInteractable>(true) : null;

        private static void SetLocalized(SerializedProperty property, string key)
        {
            if (property == null)
            {
                Warn($"Не найдено поле локализации для ключа {key}");
                return;
            }

            var entry = _texts.SharedData.GetEntry(key);
            if (entry == null)
            {
                Warn($"В таблице {TextTable} нет ключа «{key}» — запустите Docs/PO7/add_texts_to_localization.py");
                return;
            }

            property.FindPropertyRelative("m_TableReference.m_TableCollectionName").stringValue =
                "GUID:" + _texts.SharedData.TableCollectionNameGuid.ToString("N");
            property.FindPropertyRelative("m_TableEntryReference.m_KeyId").longValue = entry.Id;
            property.FindPropertyRelative("m_TableEntryReference.m_Key").stringValue = string.Empty;
        }

        private static void Set(Object target, string field, Object value)
        {
            if (!target) return;
            var so = new SerializedObject(target);
            var property = so.FindProperty(field);
            if (property == null)
            {
                Warn($"{target.GetType().Name}: нет поля {field}");
                return;
            }

            property.objectReferenceValue = value;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void SetFloat(Object target, string field, float value)
        {
            if (!target) return;
            var so = new SerializedObject(target);
            var property = so.FindProperty(field);
            if (property == null)
            {
                Warn($"{target.GetType().Name}: нет поля {field}");
                return;
            }

            property.floatValue = value;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void SetBool(Object target, string field, bool value)
        {
            if (!target) return;
            var so = new SerializedObject(target);
            var property = so.FindProperty(field);
            if (property == null)
            {
                Warn($"{target.GetType().Name}: нет поля {field}");
                return;
            }

            property.boolValue = value;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void SetEnum(Object target, string field, int index)
        {
            if (!target) return;
            var so = new SerializedObject(target);
            var property = so.FindProperty(field);
            if (property == null)
            {
                Warn($"{target.GetType().Name}: нет поля {field}");
                return;
            }

            property.enumValueIndex = index;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void SetArray(Object target, string field, Object[] values)
        {
            if (!target) return;
            var so = new SerializedObject(target);
            var property = so.FindProperty(field);
            if (property == null || !property.isArray)
            {
                Warn($"{target.GetType().Name}: нет списка {field}");
                return;
            }

            property.arraySize = values.Length;
            for (int i = 0; i < values.Length; i++)
                property.GetArrayElementAtIndex(i).objectReferenceValue = values[i];
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        private static Transform Child(Transform parent, string name)
        {
            var child = new GameObject(name).transform;
            child.SetParent(parent, false);
            return child;
        }

        /// <param name="size">x — длина вдоль forward, y — толщина, z — глубина</param>
        private static void Box(string name, Vector3 center, Vector3 size, Vector3 forward, Transform parent)
        {
            var box = GameObject.CreatePrimitive(PrimitiveType.Cube);
            box.name = PlaceholderPrefix + name;
            box.transform.SetParent(parent, false);
            box.transform.position = center;
            box.transform.rotation = Quaternion.LookRotation(forward);
            box.transform.localScale = new Vector3(size.z, size.y, size.x);
            box.isStatic = true;
        }

        private static Vector3 Flat(Vector3 direction)
        {
            direction.y = 0f;
            return direction.sqrMagnitude > 0.0001f ? direction.normalized : Vector3.forward;
        }

        private static void EnsureFolder(string path)
        {
            if (AssetDatabase.IsValidFolder(path)) return;
            var parent = Path.GetDirectoryName(path)?.Replace('\\', '/');
            EnsureFolder(parent);
            AssetDatabase.CreateFolder(parent, Path.GetFileName(path));
        }

        private static void Warn(string message)
        {
            Warnings.Add(message);
            Debug.LogWarning("[PO7] " + message);
        }
    }
}
