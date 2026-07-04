using Cysharp.Threading.Tasks;
using System.Threading;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
[RequireComponent(typeof(RectTransform))]
public class ButtonEvent : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    private static readonly int ShakeHash = Animator.StringToHash("Shake");

    private RectTransform       rect        = null;
    private TextMeshProUGUI     text        = null;
    private Animator            animator    = null;

    [Header("Rect")]
    [SerializeField] private Vector2    DefaultRectSize     = Vector2.zero;
    [SerializeField] private Vector2    RectIncrement       = Vector2.one;
    [Header("Text")]
    [SerializeField] private float      DefaultTextSize     = 0.0f;
    [SerializeField] private float      TextIncrement       = 1.0f;
    [Header("Lerp")]
    [SerializeField] private bool       UseLerp             = false;
    [SerializeField] private float      LerpSpeed           = 1.0f;
    [Header("Sound")]
    [SerializeField] private AudioClip  hoverClip           = null;
    [SerializeField] private AudioClip  clickClip           = null;

    private CancellationTokenSource cts;

    private void Awake()
    {
        rect = GetComponent<RectTransform>();
        text = rect.GetChild(0).GetComponent<TextMeshProUGUI>();
        TryGetComponent(out animator);
        rect.sizeDelta = DefaultRectSize;
    }
    public void OnPointerEnter(PointerEventData eventData)
    {
        if (animator) animator.SetBool(ShakeHash, true);

        Shared.instance.Sound.PlayOneShotUI(hoverClip);

        if (UseLerp)
        {
            ResetCts();
            LerpTask(
                DefaultRectSize + RectIncrement,
                DefaultTextSize + TextIncrement, 
                cts.Token).Forget();
        }
        else
        {
            rect.sizeDelta = DefaultRectSize + RectIncrement;
            text.fontSize = DefaultTextSize + TextIncrement;
        }
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (animator) animator.SetBool(ShakeHash, false);

        if (UseLerp)
        {
            ResetCts();
            LerpTask(
                DefaultRectSize, 
                DefaultTextSize, 
                cts.Token).Forget();
        }
        else
        {
            rect.sizeDelta = DefaultRectSize;
            text.fontSize = DefaultTextSize;
        }
    }
    public void OnClick()
        => Shared.instance.Sound.PlayOneShotUI(clickClip);
    private void ResetCts()
    {
        cts?.Cancel();
        cts?.Dispose();

        cts = new();
    }
    private async UniTask LerpTask(Vector2 targetRect, float targetText, CancellationToken token)
    {
        Vector2 rectResult = Vector2.zero;
        float textResult = 0.0f;

        while (Vector2.Distance(rect.sizeDelta, targetRect) > 0.01f)
        {
            token.ThrowIfCancellationRequested();

            rectResult = Vector2.Lerp(
                rect.sizeDelta, 
                targetRect, 
                Time.deltaTime * LerpSpeed);

            textResult = Mathf.Lerp(
                text.fontSize, 
                targetText, 
                Time.deltaTime * LerpSpeed);

            rect.sizeDelta = rectResult;
            text.fontSize = textResult;
            await UniTask.WaitForEndOfFrame();
        }
    }
}