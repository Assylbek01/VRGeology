using UnityEngine;
using UnityEngine.Localization.Tables;
using UnityEditor;
using CSVFile;
using System.Collections;
using UnityEngine.Networking;
using System.IO;
using System;
using Unity.EditorCoroutines.Editor;
using UnityEditor.Localization;
using System.Linq;
using UnityEditor.SceneManagement;
using TaskSystem;
using UnityEditor.AddressableAssets;
using UnityEditor.AddressableAssets.Settings.GroupSchemas;

namespace BigDreamLab
{

    public class AudioTableImporter : EditorWindow
    {
        private string audioSavePath = "Assets/Project/Source/AudioTips";
        private string tablesPath = "Assets/Project/Localization/AudioLocalization";

        [MenuItem("Custom Tools/Audio Table Importer")]
        public static void ShowWindow()
        {
            GetWindow<AudioTableImporter>("Audio Table Importer");
        }

        private void OnGUI()
        {
            if (GUILayout.Button("Import Audio"))
            {
                var csvPath = EditorUtility.OpenFilePanel("Choose CSV file", "Assets/Project", "csv");
                if (!string.IsNullOrEmpty(csvPath))
                {
                    EditorCoroutineUtility.StartCoroutine(DownloadAndSetupAllLocales(csvPath), this);
                }
            }

            if (GUILayout.Button("Setup Tasks Data On Scenes"))
            {
                SetupTasksDataOnScenes();
            }
        }

        #region Downloading Audio And Setting Tables Up
        private string[][] lines;
        private string[] headers;
        private IEnumerator DownloadAndSetupAllLocales(string csvPath)
        {
            var csvFile = CSVReader.FromFile(csvPath);
            lines = csvFile.Lines().ToArray();
            headers = csvFile.Headers.ToArray();

            var locales = LocalizationEditorSettings.GetLocales();
            foreach (var locale in locales)
            {
                yield return DownloadLocale(locale.LocaleName);
                SetClips(locale.LocaleName);
                Debug.Log($"<color=green>{locale.LocaleName} is setted up</color>");
            }

            Close();
        }

        public IEnumerator DownloadLocale(string locale)
        {
            var localeAudioIndex = Array.IndexOf(headers, $"{locale}_Audio");
            if (localeAudioIndex == -1)
            {
                Debug.LogError("No audio for locale");
                yield break;
            }

            foreach (var line in lines)
            {
                if (line.Length <= localeAudioIndex) continue;

                if (!string.IsNullOrEmpty(line[localeAudioIndex]))
                {
                    var filePath = $"{audioSavePath}/{locale}/{line[0]}_{locale}.mp3";
                    var downloadLink = GoogleDriveToDownloadLink(line[localeAudioIndex]);
                    yield return DownloadAudio(downloadLink, filePath);
                }
            }
        }

        public static string GoogleDriveToDownloadLink(string link)
        {
            var splitedLine = link.Split('/');
            if (splitedLine.Length >= 5)
                return $"https://drive.usercontent.google.com/download?id={splitedLine[5]}&export=download&authuser=0";
            else
                return "";
        }

        private IEnumerator DownloadAudio(string link, string path)
        {
            if (File.Exists(path)) yield break;

            Directory.CreateDirectory(Path.GetDirectoryName(path));
            var fileName = Path.GetFileName(path);

            var uwr = new UnityWebRequest(link);
            uwr.downloadHandler = new DownloadHandlerBuffer();

            uwr.SendWebRequest();
            while (!uwr.isDone)
            {
                Debug.Log($"Downloading: {fileName} - <color=yellow>{uwr.downloadProgress}</color>");
                yield return null;
            }

            if (!string.IsNullOrEmpty(uwr.error))
            {
                Debug.Log(uwr.error);
                yield break;
            }

            File.WriteAllBytes(path, uwr.downloadHandler.data);
        }

        private void SetClips(string localeName)
        {
            var table = AssetDatabase.LoadAssetAtPath($"{tablesPath}/Audios_{localeName}.asset", typeof(AssetTable)) as AssetTable;

            EditorUtility.SetDirty(table);

            var audioLinks = headers.Select((str, index) => new { str, index })
                .Where(x => x.str.Contains("Audio"))
                .Select(x => x.index)
                .ToArray();

            foreach (var line in lines)
            {
                var clipPath = $"{audioSavePath}/{localeName}/{line[0]}_{localeName}.mp3";
                if (!File.Exists(clipPath)) continue;

                var entry = table.GetEntry(line[0]);
                if (entry == null)
                    entry = table.AddEntry(line[0], string.Empty);

                AddToAddressables(localeName, line[0]);

                entry.Guid = AssetDatabase.AssetPathToGUID(clipPath);
            }

            AssetDatabase.SaveAssetIfDirty(table);
        }

        private void AddToAddressables(string localeName, string key)
        {
            var clipPath = $"{audioSavePath}/{localeName}/{key}_{localeName}.mp3";
            var settings = AddressableAssetSettingsDefaultObject.Settings;
            var entryGuid = AssetDatabase.AssetPathToGUID(clipPath);
            var addressableEntry = settings.FindAssetEntry(entryGuid);
            if (addressableEntry == null)
            {
                var group = settings.FindGroup($"Localization-Assets-{localeName}");
                if (group == null)
                    group = settings.CreateGroup($"Localization-Assets-{localeName}", false, true, false, null, typeof(BundledAssetGroupSchema));

                addressableEntry = settings.CreateOrMoveEntry(entryGuid, group);
                addressableEntry.SetLabel($"Locale-{localeName}", true);
                addressableEntry.ReadOnly = true;
                addressableEntry.SetAddress($"{key}_{localeName}");
            }
        }



        #endregion
        #region Setting Tasks On Scenes Up
        private void SetupTasksDataOnScenes()
        {
            var scenes = AssetDatabase.FindAssets("t: Scene", new string[] { "Assets/Project/Scenes" });

            foreach (string scene in scenes)
            {
                var scenePath = AssetDatabase.GUIDToAssetPath(scene);
                EditorSceneManager.OpenScene(scenePath);

                UpdateTipsAudios();
            }
        }

        private void UpdateTipsAudios()
        {
            var scene = EditorSceneManager.GetActiveScene();
            EditorSceneManager.MarkSceneDirty(scene);

            var tasks = FindObjectsByType<MonoBehaviourTask>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            foreach (var task in tasks)
            {
                EditorUtility.SetDirty(task);
                task.Data.SetAudio();
            }

            var taskSystems = FindObjectsByType<TaskSystem.TaskSystem>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            foreach (var taskSystem in taskSystems)
            {
                EditorUtility.SetDirty(taskSystem);
                taskSystem.SetupAudioData();
            }

            var sequentialTasks = FindObjectsByType<SequentialTask>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            foreach (var sequentialTask in sequentialTasks)
            {
                EditorUtility.SetDirty(sequentialTask);
                sequentialTask.SetupAudioData();
            }

            EditorSceneManager.SaveScene(scene);
        }
        #endregion
    }
}
