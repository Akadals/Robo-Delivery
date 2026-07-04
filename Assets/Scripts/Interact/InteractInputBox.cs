using UnityEngine;
using UnityEngine.Splines;

public class InteractInputBox : Interactable
{
    [SerializeField, ReadOnly] private ConveyorSystemBase conveyor = null;
    public ConveyorSystemBase Conveyor { get => conveyor; }
    public void SetConveyor(ConveyorSystemBase conveyor)
        => this.conveyor = conveyor;
    public async override void Interact()
    {
        if (GameManager.Instance.Player.HoldItem == null) return;
        var item = GameManager.Instance.Player.HoldItem as IConveyable;
        (item as Interactable).SetIsActive(false);

        await conveyor.InputItem(item);

        item.SetCurrentConveyor(conveyor);
        conveyor.ConveyorItems[item].SetProgress(0f);

        GameManager.Instance.Player.SetHoldItem(null);
    }
    protected override void Awake() => base.Awake();
}
