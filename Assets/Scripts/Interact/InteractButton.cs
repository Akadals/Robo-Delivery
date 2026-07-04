using UnityEngine;
using UnityEngine.Events;

public class InteractButton : Interactable
{
    [SerializeField] private UnityEvent ExcuteEvent = null;
    public override void Interact()
    {
        if (!isActive || Activation) return;
        Activation = true;
        animator.SetBool(ActiveHash, Activation);
        ExcuteEvent?.Invoke();
        base.Interact();
    }
    public void SetActivationFalse()
        => animator.SetBool(ActiveHash, Activation = false);
    protected override void Awake() => base.Awake();
}
