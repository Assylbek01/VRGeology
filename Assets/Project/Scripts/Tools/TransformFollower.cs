using UnityEngine;

public class TransformFollower : MonoBehaviour
{
    [SerializeField] private Transform target;
    [SerializeField] private bool resetParent = false;
    private Vector3 initialOffset;

    void Start()
    {
        initialOffset = transform.position - target.position;

        if (resetParent)
            transform.SetParent(null);
    }

    void Update()
    {
        transform.position = target.position + initialOffset;
    }
}
