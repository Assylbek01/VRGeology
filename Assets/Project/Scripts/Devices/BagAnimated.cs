
using UnityEngine;

public class BagAnimated : Bag
{
    [SerializeField] private Animator animator;
    private void Awake()
    {
        OnFilled += CloseBag;
        OnTakeableTaken += OpenBag;
        OnCleared += OpenBag;

        OpenBag();
    }

    private void CloseBag()
    {
        animator.SetTrigger("Close");
    }

    private void OpenBag()
    {
        animator.SetTrigger("Open");
    }

    private void OnDestroy()
    {
        OnFilled -= CloseBag;
        OnTakeableTaken -= OpenBag;
        OnCleared -= OpenBag;
    }
}
