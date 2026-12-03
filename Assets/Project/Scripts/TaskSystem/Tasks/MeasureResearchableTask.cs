using Cysharp.Threading.Tasks;
using TaskSystem;
using TMPro;
using UnityEngine;

public class MeasureResearchableTask : MonoBehaviourTask
{
    [SerializeField] private MeasureTapeSimple measureTape;
    [SerializeField] private Researchable researchable;
    [SerializeField] private TextMeshProUGUI field;
    [SerializeField] private TextMeshProUGUI[] additionalFields;
    [SerializeField] private float permissibleError;
    [SerializeField] private float measureDuration = 1f;
    private bool isMeasured = false;

    public override void BeforeStart()
    {
        base.BeforeStart();
        measureTape.OnValueChanged += CheckCorrectness;
    }

    public override async UniTask Execute()
    {
        float time = 0f;

        while (time < measureDuration)
        {
            if (isMeasured)
                time += Time.deltaTime;
            else
                time = 0f;

            await UniTask.Yield();
        }
    }

    private void CheckCorrectness(float value)
    {
        isMeasured = Mathf.Abs(value - researchable.length) < permissibleError;
    }


    public override void CompleteTask()
    {
        base.CompleteTask();
        measureTape.OnValueChanged -= CheckCorrectness;

        field.text = researchable.length.ToString("0.00") + "m";
        field.gameObject.SetActive(true);

        foreach (TextMeshProUGUI addField in additionalFields)
        {
            addField.text = researchable.length.ToString("0.00") + "m";
        }
    }
}
