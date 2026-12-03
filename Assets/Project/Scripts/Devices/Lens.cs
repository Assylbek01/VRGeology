using System;
using DG.Tweening;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class Lens : MonoBehaviour
{
    [SerializeField] private XRBaseInteractable box;
    [SerializeField] private Transform lid;
    [SerializeField] private Transform lens;
    [SerializeField] private GameObject lens1;
    [SerializeField] private GameObject lens2;
    private float lensRange = 0.3f;
    private int defaultLayerMask = 1 << 0;
    private float openTime = 0.5f;
    private bool isOpened = false;
    private Quaternion closedLidRot;
    private Quaternion openedLidRot;
    private Researchable lastResearchable = null;
    public Action<Researchable> OnResearchStarted;
    public Action<Researchable> OnResearchStopped;
    private void Awake()
    {
        box.selectEntered.AddListener(OpenLid);
        box.selectExited.AddListener(CloseLid);

        closedLidRot = lid.localRotation;
        openedLidRot = closedLidRot * Quaternion.Euler(0f, 180f, 0f);
    }

    private void Update()
    {
        if (isOpened)
        {
            Ray ray = new Ray(lens.transform.position, lens.forward);
            if (Physics.Raycast(ray, out RaycastHit hit, lensRange, defaultLayerMask, QueryTriggerInteraction.Ignore))
            {
                if (hit.transform.TryGetComponent(out Researchable researchable))
                {
                    if (lastResearchable != researchable)
                    {
                        if (lastResearchable)
                            OnResearchStopped?.Invoke(lastResearchable);

                        lastResearchable = researchable;
                        OnResearchStarted?.Invoke(lastResearchable);
                    }
                }
            }


        }
    }

    private void OpenLid(SelectEnterEventArgs args)
    {
        lens1.gameObject.SetActive(true);
        lens2.gameObject.SetActive(true);
        lid.DOLocalRotateQuaternion(openedLidRot, openTime)
           .SetEase(Ease.OutCubic).OnComplete(() => isOpened = true);
    }

    private void CloseLid(SelectExitEventArgs args)
    {
        isOpened = false;
        lid.DOLocalRotateQuaternion(closedLidRot, openTime)
           .SetEase(Ease.InCubic).OnComplete(() =>
           {
               lens1.gameObject.SetActive(false);
               lens2.gameObject.SetActive(false);
           });
    }

    private void OnDestroy()
    {
        box.selectEntered.RemoveListener(OpenLid);
        box.selectExited.RemoveListener(CloseLid);
    }

}
