using Cysharp.Threading.Tasks;
using System;
using UnityEngine;
using static Enums;

[Serializable]
public class ProductInstance : Interactable, IConveyable
{
    [SerializeField, ReadOnly]
    private ProductData         data                = null;
    [SerializeField, ReadOnly]
    private int                 price               = 0;
    [SerializeField, ReadOnly]
    private bool                isDefect            = false;
    [SerializeField, ReadOnly]
    private DeliveryCity        deliveryCity        = DeliveryCity.None;
    [SerializeField, ReadOnly]
    private ConveyorSystemBase  currentConveyor     = null;

    public ProductData          Data                { get => data; }
    public int                  Price               { get => Mathf.Max(0, price); }
    public bool                 IsDefect            { get => isDefect; }
    public DeliveryCity         DeliveryCity        { get => deliveryCity; }
    public ConveyorSystemBase   CurrentConveyor     { get => currentConveyor; }

    public void Initialize(ProductData data)
    {
        this.data = data;

        price = UnityEngine.Random.Range(10, data.MaxPrice + 1);

        isDefect = UnityEngine.Random.value <=
            data.DefectProbability * 0.01f;

        deliveryCity = (DeliveryCity)UnityEngine.Random.Range(
                1,
                Enum.GetValues(typeof(DeliveryCity)).Length);
    }
    public void SetData(ProductData data)
        => this.data = data;
    public void SetCurrentConveyor(ConveyorSystemBase conveyor)
        => currentConveyor = conveyor;
    public void Remove(bool deductPrice)
    {
        if (deductPrice)
        {
            GameManager.Instance.CurrentMoney -= price;
            GameManager.Instance.LostMoney -= price;
            GameManager.Instance.NumberOfLostProducts++;
        }
        GameManager.Instance.ProductPool.Enqueue(data, this);
    }
    protected override void Update()
    {
        base.Update();
        SetIsActive(GameManager.Instance.Player.HoldItem == null);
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
