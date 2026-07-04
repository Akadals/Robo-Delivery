using UnityEngine;

public class InteractDisposer : Interactable
{
    public override void Interact()
    {
        base.Interact();
        if (GameManager.Instance.Player.HoldItem as ProductInstance)
        {
            var item = GameManager.Instance.Player.HoldItem as ProductInstance;
            if (!item.IsDefect)
            {
                GameManager.Instance.CurrentMoney -= item.Price;
                GameManager.Instance.LostMoney -= item.Price;
                GameManager.Instance.NumberOfLostProducts++;
            }
            Destroy(item.gameObject);
        }
        else if (GameManager.Instance.Player.HoldItem as BoxInstance)
        {
            var item = GameManager.Instance.Player.HoldItem as BoxInstance;
            if (!item.Data.Product.IsDefect)
            {
                GameManager.Instance.CurrentMoney -= item.Data.Product.Price;
                GameManager.Instance.LostMoney -= item.Data.Product.Price; 
                GameManager.Instance.NumberOfLostProducts++;
            }
            Destroy(item.gameObject);
        }
    }
}
