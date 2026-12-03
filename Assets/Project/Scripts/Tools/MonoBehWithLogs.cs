using UnityEngine;

public class MonoBehWithLogs : MonoBehaviour
{
    public void DebugMessage(string text)
    {
        Debug.Log(text);
    }
}
