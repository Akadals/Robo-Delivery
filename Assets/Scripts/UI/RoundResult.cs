using TMPro;
using UnityEngine;

public class RoundResult : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI maxRoundText = null;
    [SerializeField] private TextMeshProUGUI scoreText = null;
    [SerializeField] private TextMeshProUGUI lostProductsText = null;
    [SerializeField] private TextMeshProUGUI lostMoneyText = null;
    [SerializeField] private TextMeshProUGUI shippedProductsText = null;
    [SerializeField] private TextMeshProUGUI proceedsText = null;

    private void OnEnable()
    {
        maxRoundText.text = "최고 라운드: " +
            GameManager.Instance.Round;
        scoreText.text = "점수: " +
            GameManager.Instance.Score;
        lostProductsText.text = "손실된 물품 수: " +
            GameManager.Instance.NumberOfLostProducts;
        lostMoneyText.text = "손실 금액: " +
            GameManager.Instance.LostMoney;
        shippedProductsText.text = "배송된 물품 수: " +
            GameManager.Instance.NumberOfProductsShipped;
        proceedsText.text = "수익금: " +
            GameManager.Instance.Proceeds;
    }
    public void WhenNextRound()
        => Shared.instance.Scene.ChangeScene(1);
}
