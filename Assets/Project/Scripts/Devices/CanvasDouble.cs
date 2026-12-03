using System;
using System.Collections.Generic;
using System.Linq;
using Cysharp.Threading.Tasks;
using TaskSystem;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BigDreamLab
{
    public class CanvasDoubleButtonsPair
    {
        public CanvasDoubleButtonsPair(Button buttonA, Button buttonB)
        {
            _buttonA = buttonA;
            _buttonB = buttonB;
            _buttonA.onClick.AddListener(OnClickA);
            _buttonB.onClick.AddListener(OnClickB);
        }
        ~CanvasDoubleButtonsPair()
        {
            _buttonA.onClick.RemoveListener(OnClickA);
            _buttonB.onClick.RemoveListener(OnClickB);
        }

        private Button _buttonA;
        private Button _buttonB;

        private void OnClickA()
        {
            _buttonB.onClick.RemoveListener(OnClickB);
            _buttonB.onClick.Invoke();
            _buttonB.onClick.AddListener(OnClickB);
        }

        private void OnClickB()
        {
            _buttonA.onClick.RemoveListener(OnClickA);
            _buttonA.onClick.Invoke();
            _buttonA.onClick.AddListener(OnClickA);
        }
    }

    public class CanvasDouble : MonoBehaviour
    {
        [SerializeField] private GameObject _mainCanvas;
        [SerializeField] private Transform _targetPositionAndParent;
        [SerializeField] private Vector3 _targetScale;
        [SerializeField] private bool disableMainCanvas;
        [SerializeField] private List<TextMeshProUGUI> synchronizeTPM;

        private GameObject[] _doubledCanvasObjects;
        private GameObject[] _mainCanvasObjects;
        private GameObject _doubledCanvas;

        private void Start()
        {
            _doubledCanvas = InstantiateCanvas();
            GetChildren();
            AddListeners();
            SetupTasks();
            DisableCanvas();
            SynchronizeTPMs();

            if (disableMainCanvas)
                _mainCanvas.gameObject.SetActive(false);
        }

        private GameObject InstantiateCanvas()
        {
            var newCanv = Instantiate(_mainCanvas, _targetPositionAndParent);
            newCanv.transform.SetLocalPositionAndRotation(Vector3.zero, Quaternion.identity);
            newCanv.transform.localScale = _targetScale;
            newCanv.gameObject.SetActive(true);
            return newCanv;
        }

        private async void DisableCanvas()
        {
            await UniTask.NextFrame();
            _targetPositionAndParent.gameObject.SetActive(false);
        }

        private void GetChildren()
        {
            _doubledCanvasObjects = _doubledCanvas.GetComponentsInChildren<Transform>(true).Select(v => v.gameObject).ToArray();
            _mainCanvasObjects = _mainCanvas.GetComponentsInChildren<Transform>(true).Select(v => v.gameObject).ToArray();
        }

        private CanvasDoubleButtonsPair[] _buttonPairs;

        private void AddListeners()
        {
            var _mainCanvButtons = _mainCanvas.GetComponentsInChildren<Button>(true);
            var _doubledCanvButtons = _doubledCanvas.GetComponentsInChildren<Button>(true);
            _buttonPairs = new CanvasDoubleButtonsPair[_mainCanvButtons.Length];

            for (int i = 0; i < _mainCanvButtons.Length; i++)
            {
                _buttonPairs[i] = new CanvasDoubleButtonsPair(_mainCanvButtons[i], _doubledCanvButtons[i]);
            }
        }

        private void SetupTasks()
        {
            var mainTasks = _mainCanvas.GetComponentsInChildren<MonoBehaviourTask>();
            var doubleTasks = _doubledCanvas.GetComponentsInChildren<MonoBehaviourTask>();

            for (int i = 0; i < doubleTasks.Length; i++)
            {
                var activatables = doubleTasks[i].Activatables;
                mainTasks[i].Activatables.AddRange(activatables);
            }
        }

        private void SynchronizeTPMs()
        {
            if (synchronizeTPM.Count == 0)
                return;

            var _mainCanvTexts = _mainCanvas.GetComponentsInChildren<TextMeshProUGUI>(true);
            var _doubledCanvTexts = _doubledCanvas.GetComponentsInChildren<TextMeshProUGUI>(true);

            for (int i = 0; i < _mainCanvTexts.Length; i++)
            {
                TextMeshProUGUI mainTMP = _mainCanvTexts[i];
                TextMeshProUGUI doubledTMP = _doubledCanvTexts[i];

                if (synchronizeTPM.Contains(mainTMP))
                {
                    mainTMP.BindOnTextChanged(text =>
                    {
                        doubledTMP.text = text;
                    });
                }

            }
        }
    }
}

public static class TMPTextExtensions
{
    public static void BindOnTextChanged(this TextMeshProUGUI tmp, Action<string> callback)
    {
        var watcher = tmp.GetComponent<TMPTextWatcher>();
        if (watcher == null)
        {
            watcher = tmp.gameObject.AddComponent<TMPTextWatcher>();
        }

        watcher.OnTextChanged += callback;
    }
}

class TMPTextWatcher : MonoBehaviour
{
    public event Action<string> OnTextChanged;

    private TextMeshProUGUI tmp;
    private string lastText;

    private void Awake()
    {
        tmp = GetComponent<TextMeshProUGUI>();
        lastText = tmp.text;
    }

    private void Update()
    {
        if (tmp.text != lastText)
        {
            lastText = tmp.text;
            OnTextChanged?.Invoke(lastText);
        }
    }
}
