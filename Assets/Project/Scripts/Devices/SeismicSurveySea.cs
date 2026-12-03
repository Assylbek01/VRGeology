using UnityEngine;
using DG.Tweening;

public class SeismicSurveySea : MonoBehaviour
{
    [SerializeField] private SurveyPreset[] presets;
    [SerializeField] private Material lineMaterial; // чтобы задать материал линии
    private float lineWidth = 0.4f;
    [SerializeField] private float animDuration = 1f;

    void Start()
    {
        float delay = 2; 
        foreach (SurveyPreset preset in presets)
        {
            Vector3 dir = preset.Direction.normalized;

            // пускаем луч
            if (preset.Collider.Raycast(new Ray(transform.position, dir), out RaycastHit hit, 1000f))
            {
                // создаем LineRenderer
                GameObject lineObj = new GameObject("SurveyLine");
                lineObj.transform.SetParent(transform);

                LineRenderer lr = lineObj.AddComponent<LineRenderer>();
                lr.material = lineMaterial;
                lr.startWidth = lineWidth;
                lr.endWidth = lineWidth;
                lr.positionCount = 3; // теперь три точки

                Vector3 start = transform.position;
                Vector3 middle = hit.point;

                Vector3 shift = middle - start;
                shift.y = 0;
                Vector3 end = new Vector3(hit.point.x + shift.magnitude, start.y, hit.point.z); // отражение на высоте старта

                // Изначально все точки в начале
                lr.SetPosition(0, start);
                lr.SetPosition(1, start);
                lr.SetPosition(2, start);

                // Анимация
                Sequence seq = DOTween.Sequence();

                seq.AppendInterval(delay);

                seq.AppendCallback(() => lr.SetPosition(0, start));

                // анимируем до попадания
                seq.Append(DOTween.To(
                    () => lr.GetPosition(1),
                    p => lr.SetPosition(1, p),
                    middle,
                    animDuration
                ).SetEase(Ease.Linear).OnComplete(()=>lr.SetPosition(2,lr.GetPosition(1))));

                // анимируем отражение
                seq.Append(DOTween.To(
                    () => lr.GetPosition(2),
                    p => lr.SetPosition(2, p),
                    end,
                    animDuration
                ).SetEase(Ease.Linear));
                delay++;
            }
        }
    }

#if UNITY_EDITOR
    private void OnDrawGizmosSelected()
    {
        if (presets == null) return;

        Gizmos.color = Color.cyan;
        foreach (SurveyPreset preset in presets)
        {
            Gizmos.DrawRay(
                transform.position,
                preset.Direction.normalized * 100f
            );
        }
    }
#endif

    [System.Serializable]
    private class SurveyPreset
    {
        [field: SerializeField] public Collider Collider { get; private set; }
        [field: SerializeField] public Vector3 Direction { get; private set; }
    }
}
