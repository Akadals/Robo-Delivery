using Cysharp.Threading.Tasks;
using System;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using static Util;

public class GameManager : MonoBehaviour
{
    private static GameManager instance = null;
    public static GameManager Instance { get => instance; }

    public static List<ProductData>                     products        = null;
    public static List<BoxData>                         boxes           = null;


    private ObjectPool<ProductData, ProductInstance>    productPool     = null;
    private ObjectPool<BoxData,     BoxInstance>        boxPool         = null;

    public ObjectPool<ProductData,  ProductInstance>    ProductPool     { get => productPool; }
    public ObjectPool<BoxData,      BoxInstance>        BoxPool         { get => boxPool; }

    [SerializeField] private int poolSizePerProduct = 10;
    [SerializeField] private int poolSizePerBox     = 10;

    private PlayerController player = null;
    public PlayerController Player { get => player; }

    [SerializeField, ReadOnly] private int round = 1;
    [SerializeField, ReadOnly] private int remainingTime = 0;
    [SerializeField, ReadOnly] private int numberOfLostProducts = 0;
    [SerializeField, ReadOnly] private int numberOfProductsShipped = 0;
    [SerializeField, ReadOnly] private int lostMoney = 0;
    [SerializeField, ReadOnly] private int proceeds = 0;
    [SerializeField, ReadOnly] private int score = 0;
    [Space(10)]
    [SerializeField] private int initialCapital = 0;
    [SerializeField] private int timeLimit = 300;
    [SerializeField] private int currentMoney = 0;
    [SerializeField] private float moneyCountSpeed = 1.0f;
    [Space(10)]
    [SerializeField] private TextMeshProUGUI moneyText = null;
    [SerializeField] private TextMeshProUGUI roundText = null;
    [SerializeField] private TextMeshProUGUI remainingText = null;

    private float displayMoney = 0.0f;

    public int Round { get =>  round; set => round = value; }
    public int NumberOfLostProducts { get => numberOfLostProducts; set => numberOfLostProducts = value; }
    public int NumberOfProductsShipped { get => numberOfProductsShipped; set => numberOfProductsShipped = value; }
    public int LostMoney { get => lostMoney; set => lostMoney = value; }
    public int Proceeds { get => proceeds; set => proceeds = value; }
    public int Score { get => score; set => score = value; }
    public int CurrentMoney { get => currentMoney; set => currentMoney = value; }

    private bool isGameOver = false;
    private bool isRoundEnd = false;

    public bool IsGameOver { get => isGameOver; }
    public bool IsRoundEnd { get => isRoundEnd; }

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(this);

            player = FindAnyObjectByType<PlayerController>();
            products = Resources.LoadAll<ProductData>("Scriptable/Product").ToList();
            boxes = Resources.LoadAll<BoxData>("Scriptable/Box").ToList();
            productPool = new(products, poolSizePerProduct);
            boxPool = new(boxes, poolSizePerBox);
            Shared.instance.Popup.Push(Enums.Popups.Start);
            isRoundEnd = false;
            isGameOver = false;
            Shared.instance.Sound.PlayBGM(1);

            moneyText.text = "\\" + currentMoney.ToString("N0");
            roundText.text = "Round " + round;
            remainingTime = timeLimit;
            displayMoney = currentMoney = initialCapital;
            CountDown().Forget();
            CountMoney().Forget();
        }
        else
        {
            instance.Initialize();
            Destroy(gameObject);
        }

    }
    public void Initialize()
    {
        player = FindAnyObjectByType<PlayerController>();
        player.SetMoveable(true);

        round++;
        remainingTime = timeLimit;
        score =
        numberOfLostProducts =
        numberOfProductsShipped =
        proceeds =
        lostMoney = 0;
        isRoundEnd = false;
        isGameOver = false;
        Shared.instance.Sound.PlayBGM(1);

        moneyText.text = "\\" + currentMoney.ToString("N0");
        roundText.text = "Round " + round;
    }
    private void Update()
    {
        if (!isGameOver && !isRoundEnd && Shared.instance.Popup.Peek == Enums.Popups.None)
        {
            Player.SetMoveable(true);
            MouseLock(true);
        }
    }
    public void MouseLock(bool activation)
    {
        Cursor.visible = !activation;
        Cursor.lockState = activation ? CursorLockMode.Locked : CursorLockMode.None;
    }
    private async UniTask CountDown()
    {
        while(true)
        {
            if (remainingTime == 0 && !isRoundEnd)
            {
                isRoundEnd = true;
                Shared.instance.Popup.Push(Enums.Popups.RoundSummary);
                player.SetMoveable(false);
                MouseLock(false);
            }
            if (isRoundEnd || isGameOver)
            {
                await UniTask.WaitForEndOfFrame();
                continue;
            }
            remainingTime--;
            remainingTime = Mathf.Clamp(remainingTime, 0, timeLimit);
            remainingText.text =
                (remainingTime / 60).ToString() +
                ":" +
                (remainingTime % 60).ToString("00");
            score++;
                
            await UniTask.WaitForSeconds(1);
        }
    }
    private async UniTask CountMoney()
    {
        while (true)
        {
            if (isRoundEnd || isGameOver)
            {
                await UniTask.WaitForEndOfFrame();
                continue;
            }
            currentMoney = Mathf.Clamp(currentMoney, 0, int.MaxValue);
            displayMoney = Mathf.MoveTowards(
            displayMoney,
            currentMoney,
            moneyCountSpeed * Time.deltaTime);
            moneyText.text = "\\" +
                Mathf.RoundToInt(displayMoney).ToString("N0");
            if (displayMoney == 0 && !isGameOver)
            {
                isGameOver = true;
                Shared.instance.Popup.Push(Enums.Popups.GameOver);
                player.SetMoveable(false);
                MouseLock(false);
            }
            await UniTask.WaitForEndOfFrame();
        }
    }
}
