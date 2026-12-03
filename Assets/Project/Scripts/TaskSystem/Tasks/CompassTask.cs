using Cysharp.Threading.Tasks;
using TaskSystem;
using UnityEngine;

public class CompassTask : MonoBehaviourTask
{
    [SerializeField] private Compass compass;
    [SerializeField] private Transform target;
    private float tolerance = 10f;
    private float holdTime = 2f;
    private float targetAzimuth;

    public override async UniTask Execute()
    {
        float heldTime = 0f;

        while (heldTime < holdTime && compass)
        {
            targetAzimuth = GetTargetAzimuth();
            float currentAzimuth = compass.Azimuth;

            float diff = Mathf.Abs(Mathf.DeltaAngle(currentAzimuth, targetAzimuth));
            if (diff <= tolerance)
                heldTime += Time.deltaTime;
            else
                heldTime = 0f;

            await UniTask.Yield();
        }
    }

    private float GetTargetAzimuth()
    {
        Vector3 worldNorth = new Vector3(compass.NorthDirection.x, 0f, compass.NorthDirection.z).normalized;
        Vector3 toTarget = target.position - compass.transform.position;
        toTarget.y = 0f;
        toTarget.Normalize();

        float angle = Vector3.SignedAngle(toTarget, worldNorth, Vector3.up); // поменяли местами
        if (angle < 0f) angle += 360f;

        return angle;
    }




}
