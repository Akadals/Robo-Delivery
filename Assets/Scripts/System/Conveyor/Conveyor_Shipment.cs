using UnityEngine;
using static Enums;

public class Conveyor_Shipment : ConveyorSystemBase
{
    [SerializeField] private DeliveryCity deliveryCity = DeliveryCity.None;
    protected override void Update()
    {
        base.Update();
        InputBox.SetIsActive(
        (GameManager.Instance.Player.HoldItem as
        BoxInstance) != null &&
        ConveyorItems.Count < MaxCapacity);
    }
    protected override void HandleArrival(IConveyable item)
    {
        RemoveItem(item);
        var box = item as BoxInstance;
        if (box.Data.Product.DeliveryCity == deliveryCity &&
            !box.Data.Product.IsDefect &&
            box.Data.PackagingCondition != PackagingCondition.Bad)
        {
            GameManager.Instance.CurrentMoney += box.Data.Product.Price;
            GameManager.Instance.Proceeds += box.Data.Product.Price;
            GameManager.Instance.NumberOfProductsShipped++;
            GameManager.Instance.Score += 1000;
        }
        else
        {
            GameManager.Instance.CurrentMoney -= box.Data.Product.Price;
            GameManager.Instance.LostMoney -= box.Data.Product.Price;
            GameManager.Instance.NumberOfLostProducts++;
        }
        box.Remove();
    }
}
