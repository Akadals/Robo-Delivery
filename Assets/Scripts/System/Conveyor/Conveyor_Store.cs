using Cysharp.Threading.Tasks;
using UnityEngine;

public class Conveyor_Store : ConveyorSystemBase
{
   
    [SerializeField] private float      storeInterval       = 1.0f;
    [SerializeField] private Transform  parant              = null;

    public float StoreInterval { get => storeInterval; }
    private void Start()
        => StoreItem().Forget();
    public void SetStoreInterval(float storeInterval)
        => this.storeInterval = storeInterval;
    protected override void HandleArrival(IConveyable item)
    {
        RemoveItem(item);
        var product = item as ProductInstance;
        product.Remove(true);
    }
    private async UniTask StoreItem()
    {
        while (true)
        {
            if (GameManager.Instance.IsGameOver ||
                GameManager.Instance.IsRoundEnd) return;
            await UniTask.WaitForSeconds(storeInterval);

            if (!Activation || ConveyorItems.Count >= MaxCapacity) continue;

            var data = GameManager.products[Random.Range(0, GameManager.products.Count)];
            var product = GameManager.Instance.ProductPool.Dequeue(data);
            var obj = product.transform;

            obj.parent = parant;
            obj.position =
                SplinePath.transform.TransformPoint(
                    SplinePath.Spline[0].Position);

            product.SetCurrentConveyor(this);
            product.Initialize(data);

            AddItem(product);

            if (OutputAvailability) OutputArea.interactables.Add(product);
        }
    }
}
