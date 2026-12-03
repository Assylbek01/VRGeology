using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.XR.Interaction.Toolkit.UI;

public class DebugConsole : MonoBehaviour
{
    public static DebugConsole Instance { get; private set; }

    [SerializeField] private LazyFollow follower;
    [SerializeField] private Canvas canvas;

    [Header("Triple Click Activation")]
    [SerializeField] private InputActionProperty activationAction;
    [SerializeField] private float tripleClickTime = 0.5f;

    private int clickCount = 0;
    private float lastClickTime = 0f;
    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
        }
        else
        {
            Instance = this;
            transform.parent = null;
            DontDestroyOnLoad(gameObject);
        }
    }

    void OnEnable()
    {
        activationAction.action.Enable();
    }

    void OnDisable()
    {
        activationAction.action.Disable();
    }

    void Update()
    {
        if (activationAction.action.WasPressedThisFrame())
        {
            float timeSinceLastClick = Time.time - lastClickTime;

            if (timeSinceLastClick <= tripleClickTime)
            {
                clickCount++;
            }
            else
            {
                clickCount = 1;
            }

            lastClickTime = Time.time;

            if (clickCount >= 3)
            {
                ToggleDebugPanel();
                clickCount = 0;
            }
        }
    }

    void ToggleDebugPanel()
    {
        if (!canvas.enabled)
        {
            follower.enabled = true;
            canvas.enabled = true;
        }
        else
        {
            follower.enabled = false;
            canvas.enabled = false;
            follower.transform.position = Vector3.up * 1000;
        }
    }
}
