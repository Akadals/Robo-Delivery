using UnityEngine;
using static Enums;

public class Conveyor_Packaging : ConveyorSystemBase
{
    private BoxData insertedBox = null;
    private ProductInfo insertedProduct = null;

    private bool productArrived = false;
    private bool boxArrived = false;
    protected override void Update()
    {
        base.Update();
        InputBox.SetIsActive(
        (GameManager.Instance.Player.HoldItem as
        ProductInstance) != null &&
        ConveyorItems.Count < MaxCapacity &&
            !productArrived);
    }
    protected override void HandleArrival(IConveyable item)
    {
        var product = item as ProductInstance;
        if (product != null)
        {
            GameManager.Instance.ProductPool.Enqueue(product.Data, product);
            insertedProduct = new(
                product.Price, 
                product.IsDefect, 
                product.DeliveryCity,
                product.Data.BoxSize);
            RemoveItem(item);
            productArrived = true;
        }

        var box = item as BoxInstance;
        if (box != null)
        {
            if (ConveyorItems[box].Index == 2)
            {
                box.transform.parent = null;
                box.Coll.enabled = true;
                box.Rigid.constraints = RigidbodyConstraints.None;
                box.Rigid.useGravity = true;
                return;
            }
            GameManager.Instance.BoxPool.Enqueue(insertedBox, box);
            RemoveItem(item);
            boxArrived = true;
        }

        if (boxArrived && productArrived) Packing();

    }
    public void InsertBox(int boxSize)
    {
        if (insertedBox != null) return;

        BoxData key = null;
        foreach (var item in GameManager.boxes)
        { 
            if(item.BoxSize == (BoxSize)boxSize)
            {
                key = item;
                break;
            }
        }

        var box = GameManager.Instance.BoxPool.Dequeue(key);

        box.transform.parent = transform;
        box.transform.position =
            SplinePath.transform.TransformPoint(
                SplinePath.Splines[1][0].Position);

        box.SetData(key);
        box.SetCurrentConveyor(this);
        box.SetIsActive(false);

        insertedBox = key;

        GameManager.Instance.CurrentMoney -= key.Price;
        GameManager.Instance.Score += 10;

        SetMaxCapacity(MaxCapacity + 1);
        AddItem(box, 1);
    }
    private void Packing()
    {
        bool isGood = insertedProduct.BoxSize == insertedBox.BoxSize;

        BoxInstance packagedBox = null;

        if (isGood)
        {
            packagedBox = GameManager.Instance.BoxPool.Dequeue(insertedBox);
            GameManager.Instance.Score += 100;
        }
        else
        {
            foreach (var item in GameManager.boxes)
            {
                if (item.PackagingCondition == PackagingCondition.Bad)
                {
                    packagedBox = GameManager.Instance.BoxPool.Dequeue(item);
                    break;
                }
            }
        }

        packagedBox.transform.position =
            SplinePath.transform.TransformPoint(
            SplinePath.Splines[2][0].Position);

        packagedBox.SetData(insertedBox);
        packagedBox.Data.SetProduct(insertedProduct);
        packagedBox.SetCurrentConveyor(this);

        SetMaxCapacity(MaxCapacity);
        AddItem(packagedBox, 2);

        insertedProduct = null;
        insertedBox = null;
        productArrived = false;
        boxArrived = false;
    }
}
