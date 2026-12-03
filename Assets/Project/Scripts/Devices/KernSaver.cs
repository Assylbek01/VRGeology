using System.Collections.Generic;
using UnityEngine;

public class KernSaver : MonoBehaviour
{
    [SerializeField] private List<Rigidbody> kerns;

    private void OnTriggerEnter(Collider other)
    {
        Rigidbody rb = other.attachedRigidbody;
        if (rb && kerns.Remove(rb))
        {
            rb.constraints = RigidbodyConstraints.None;
            rb.isKinematic = true;
        }
    }
}
