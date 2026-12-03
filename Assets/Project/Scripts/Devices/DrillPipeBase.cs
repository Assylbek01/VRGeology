using System;
using UnityEngine;

public abstract class DrillPipeBase : MonoBehaviour
{
    [SerializeField] protected Transform pipe;
    public event Action OnKernsReady;
    public virtual void Drill()
    {

    }

    protected virtual void EnableKerns()
    {
        OnKernsReady?.Invoke();
    }
}
