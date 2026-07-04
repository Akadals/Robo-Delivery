using UnityEngine;
using static Enums;

[CreateAssetMenu]
public class BoxData : ScriptableObject, IPoolable
{
    private ProductInfo product = null;

    [SerializeField] private GameObject             boxObject           = null;
    [SerializeField] private BoxSize                boxSize             = BoxSize.None;
    [SerializeField] private PackagingCondition     packagingCondition  = PackagingCondition.Good;
    [SerializeField] private int                    price               = 0;
    public ProductInfo                  Product             { get => product; }
    public GameObject                   PoolObject          { get => boxObject; }
    public BoxSize                      BoxSize             { get => boxSize; }
    public PackagingCondition           PackagingCondition  { get => packagingCondition; }
    public int                          Price               { get => price; }

    public void SetProduct(ProductInfo product)
        => this.product = product;
}
