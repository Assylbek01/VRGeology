using System;
using System.Collections.Generic;
using BigDreamLab;
using UnityEngine;

public class Detector : MonoBehaviour
{
    [SerializeField] private List<Collider> validColliders;
    [SerializeField] private ActivatableObjects activatableObjects;
    private bool isActive;
    private int counter = 0;
    public event Action OnActivated;
    public event Action OnDeactivated;

    private void OnTriggerEnter(Collider other)
    {
        if (validColliders.Contains(other))
        {
            counter++;

            if (!isActive && counter > 0)
            {
                isActive = true;
                activatableObjects.Activate();
                OnActivated?.Invoke();
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (validColliders.Contains(other))
        {
            counter--;

            if (isActive && counter == 0)
            {
                isActive = false;
                activatableObjects.Deactivate();
                OnDeactivated?.Invoke();
            }
        }
    }
}
