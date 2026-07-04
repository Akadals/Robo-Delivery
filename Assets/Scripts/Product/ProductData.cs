using UnityEngine;
using static Enums;

[CreateAssetMenu]
public class ProductData : ScriptableObject, IPoolable
{
    [SerializeField] 
    private GameObject      productObject       = null;
    [SerializeField] 
    private BoxSize         boxSize             = BoxSize.None;
    [SerializeField, Range(10, 10000)]
    private int             maxPrice            = 10;
    [SerializeField, Range(0, 100)]
    private int             defectProbability   = 0;

    public GameObject       ProductObject       { get => productObject; }
    public string           ProductName         { get => productObject.name; }
    public BoxSize          BoxSize             { get => boxSize; }
    public int              MaxPrice            { get => maxPrice; }
    public int              DefectProbability   { get => defectProbability; }
    public GameObject       PoolObject          { get => productObject; }
}
