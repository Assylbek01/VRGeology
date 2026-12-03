using UnityEngine;

public class Scrubber : MonoBehaviour
{
    [SerializeField] private Transform tip;
    private Scrubbable lastScrubbable;
    private Ray ray;

    private void Update()
    {
        if (lastScrubbable)
        {
            ray = new Ray(transform.position, transform.forward);
            if (lastScrubbable.PaintCollider.Raycast(ray, out RaycastHit hit, 0.1f))
            {
                lastScrubbable.PaintAtUV(hit.textureCoord);
            }
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent(out Scrubbable scrubbable))
        {
            lastScrubbable = scrubbable;
            SpawnScrubbingPS();
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.TryGetComponent(out Scrubbable scrubbable))
        {
            if (lastScrubbable == scrubbable)
            {
                SpawnScrubbingPS();
                lastScrubbable = null;
            }
        }
    }

    private void SpawnScrubbingPS()
    {
        if (!lastScrubbable)
            return;

        ray = new Ray(transform.position, transform.forward);
        if (lastScrubbable.PaintCollider.Raycast(ray, out RaycastHit hit, 0.1f))
        {
            Vector3 point = hit.point;
            Quaternion rotation = Quaternion.LookRotation(-ray.direction);

            Instantiate(lastScrubbable.ScrubbingPS, point, rotation);
        }
    }

#if UNITY_EDITOR
    private void OnDrawGizmosSelected()
    {
        if (lastScrubbable)
        {
            Gizmos.DrawRay(transform.position, transform.forward * 0.1f);
        }
    }
#endif
}
