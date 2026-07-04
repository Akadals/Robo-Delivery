using Cysharp.Threading.Tasks;
using TMPro;
using UnityEngine;

public class Conveyor_Invoice : ConveyorSystemBase
{
    [SerializeField] private float invoiceInterval = 3.0f;
    [SerializeField] private TextMeshProUGUI invoiceText = null;

    public float InvoiceInterval { get => invoiceInterval; }
    private void OnTriggerEnter(Collider other)
    {
        var comp = other.GetComponent<BoxInstance>();
        if (ConveyorItems.ContainsKey(comp))
        {
            OutputArea.interactables.Add(comp);
            Scan(comp).Forget();
        }
    }
    protected override void Update()
    {
        base.Update();
        InputBox.SetIsActive(
        (GameManager.Instance.Player.HoldItem as
        BoxInstance) != null &&
        ConveyorItems.Count < MaxCapacity);
    }
    private async UniTask Scan(BoxInstance item)
    {
        SetActivation(false);

        invoiceText.text = "Scanning...";

        await UniTask.WaitForSeconds(InvoiceInterval);

        invoiceText.text = item.Data.Product.DeliveryCity.ToString();

        SetActivation(true);
    }
}
