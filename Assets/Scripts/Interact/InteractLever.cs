using UnityEngine;
using UnityEngine.Events;

[RequireComponent(typeof(Animator))]
public class InteractLever : Interactable
{
    [SerializeField] private UnityEvent ActiveEvent = null;
    [SerializeField] private UnityEvent DeActiveEvent = null;

    public override void Interact()
    {
        if (!isActive) return;
        Activation = !Activation;
        animator.SetBool(ActiveHash, Activation);
        if (Activation) ActiveEvent?.Invoke();
        else DeActiveEvent?.Invoke();
        base.Interact();
    }

    override protected void Awake() => base.Awake();
}
