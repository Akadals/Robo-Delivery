using Cysharp.Threading.Tasks;
using TMPro;
using UnityEngine;

public class Conveyor_DefectInspector : ConveyorSystemBase
{
    [SerializeField] private float              inspectInterval     = 3.0f;
    [Space(10)]
    [SerializeField] private TextMeshProUGUI    nameText            = null;
    [SerializeField] private TextMeshProUGUI    defectivenessText   = null;
    [SerializeField] private TextMeshProUGUI    priceText           = null;
    [SerializeField] private TextMeshProUGUI    boxSizeText         = null;
    [SerializeField] private TextMeshProUGUI    scanningText        = null;

    public float InspectInterval { get => inspectInterval; }
    protected override void Update()
    {
        base.Update();
        InputBox.SetIsActive(
        (GameManager.Instance.Player.HoldItem as
        ProductInstance) != null &&
        ConveyorItems.Count < MaxCapacity);
    }
    private void OnTriggerEnter(Collider other)
    {
        var comp = other.GetComponent<ProductInstance>();
        if (ConveyorItems.ContainsKey(comp))
        {
            OutputArea.interactables.Add(comp);
            Scan(comp).Forget();
        }
    }
    private async UniTask Scan(ProductInstance item)
    {
        SetActivation(false);

        nameText.text = string.Empty;
        defectivenessText.text = string.Empty;
        priceText.text = string.Empty;
        boxSizeText.text = string.Empty;
        scanningText.text = "Scanning...";

        await UniTask.WaitForSeconds(InspectInterval);

        nameText.text = "Item Name : " + item.Data.name;
        defectivenessText.text =
            "Defectiveness : " + 
            (item.IsDefect ? 
            "<color=red>Defective</color>" : 
            "Normal");
        priceText.text = "Price : \\" + item.Price.ToString();
        boxSizeText.text = "Box Size : " + item.Data.BoxSize.ToString();
        scanningText.text = string.Empty;

        SetActivation(true);
    }
}
