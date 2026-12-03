using UnityEngine;
using UnityEngine.Localization;

public class InvalidZones : MonoBehaviour
{
    [SerializeField] private Collider expectedCollider;
    [SerializeField] private Popup popup;
    [SerializeField] private LocalizedString warningText;
    [SerializeField] private bool reverse = false;

    private void OnTriggerEnter(Collider other)
    {
        if (expectedCollider == other)
        {
            if (reverse)
                popup.Hide();
            else
                popup.Show();
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (expectedCollider == other)
        {
            if (reverse)
                popup.Show();
            else
                popup.Hide();
        }
    }
}
