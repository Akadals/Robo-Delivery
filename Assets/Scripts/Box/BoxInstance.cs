using Cysharp.Threading.Tasks;
using UnityEngine;

public class BoxInstance : Interactable, IConveyable
{
    [SerializeField, ReadOnly] private BoxData             data                = null;
    [SerializeField, ReadOnly] private ConveyorSystemBase  currentConveyor     = null;

    public BoxData              Data                { get => data; }
    public ConveyorSystemBase   CurrentConveyor     { get => currentConveyor; }

    public void SetCurrentConveyor(ConveyorSystemBase conveyor)
        => currentConveyor = conveyor;
    public void SetData(BoxData data)
        => this.data = data;

    public void Remove()
        => GameManager.Instance.BoxPool.Enqueue(data, this);
    protected override void Update()
    {
        base.Update();
        SetIsActive(
            data.Product != null && 
            GameManager.Instance.Player.HoldItem == null);
    }
    public override void Interact()
    {
        Coll.enabled = false;
        Rigid.constraints = RigidbodyConstraints.FreezeAll;
        Rigid.useGravity = false;

        GameManager.Instance.Player.SetHoldItem(this);
        if (currentConveyor != null)
        {
            currentConveyor.RemoveItem(this);
            SetCurrentConveyor(null);
        }
    }
}
