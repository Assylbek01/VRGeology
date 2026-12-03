using Cysharp.Threading.Tasks;
using UnityEngine;

public class Chisel : MonoBehaviour
{
    private float hitThreshold = 0.05f;
    private float cooldown = 0.2f;
    private bool canHit = true;

    void OnCollisionEnter(Collision collision)
    {
        if (!canHit) return;

        float impulse = collision.impulse.magnitude;
        if (impulse > hitThreshold)
        {
            RaycastHit hit;
            Ray ray = new Ray(transform.position, transform.forward);
            if (Physics.Raycast(ray, out hit, 0.1f, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
            {
                if (hit.transform.TryGetComponent(out Ditch ditch))
                {
                    Rigidbody piece = ditch.Hit(hit.point - transform.forward * 0.12f, impulse);
                    if (piece)
                        piece.AddForce(-ray.direction.normalized, ForceMode.VelocityChange);
                    LaunchCooldown();
                }
            }
        }
    }

    private async void LaunchCooldown()
    {
        canHit = false;
        await UniTask.Delay(System.TimeSpan.FromSeconds(cooldown));
        canHit = true;
    }

#if UNITY_EDITOR
    private void OnDrawGizmosSelected()
    {
        Gizmos.DrawRay(transform.position, transform.forward * 0.1f);
    }
#endif
}
