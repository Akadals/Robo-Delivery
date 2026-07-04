using Cysharp.Threading.Tasks;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Splines;

public class ConveyorSystemBase : MonoBehaviour
{
    [Serializable]
    public class SplineProgress
    {
        private readonly int index = 0;
        private readonly float splineLength = 0f;
        private float progress = 0f;

        public int Index { get => index; }
        public float SplineLength { get => splineLength; }
        public float Progress { get => progress; }

        public SplineProgress(SplineContainer spline, int index)
        {
            this.index = index;

            splineLength = spline.Splines[index].CalculateLength(
                spline.transform.localToWorldMatrix);
        }
        public void AddProgress(float progress)
            => this.progress += progress;
        public void SetProgress(float progress)
            => this.progress = progress;
    }


    [SerializeField] private bool inputAvailability = false;
    [SerializeField] private bool outputAvailability = false;
    [Space(10)]
    [SerializeField] private bool activation = false;
    [Space(10)]
    [SerializeField] private SplineContainer splinePath = null;
    [SerializeField] private float conveyorSpeed = 1.0f;
    [SerializeField] private int maxCapacity = 1;
    [Space(10)]
    [SerializeField] private InteractableArea inputArea = null;
    [SerializeField] private InteractableArea outputArea = null;
    [Space(10)]
    [SerializeField, ReadOnly] private Dictionary<IConveyable, SplineProgress> conveyorItems = new();
    [SerializeField, ReadOnly] private InteractInputBox inputBox = null;

    public bool Activation { get => activation; }
    public SplineContainer SplinePath { get => splinePath; }
    public float ConveyorSpeed { get => conveyorSpeed; }
    public int MaxCapacity { get => maxCapacity; }
    public bool InputAvailability { get => inputAvailability; }
    public bool OutputAvailability { get => outputAvailability; }
    public InteractableArea InputArea { get => inputArea; }
    public InteractableArea OutputArea { get => outputArea; }
    public Dictionary<IConveyable, SplineProgress> ConveyorItems { get => conveyorItems; }
    public InteractInputBox InputBox { get => inputBox; }

    protected virtual void Awake()
    {
        if (inputAvailability)
        {
            inputBox = Instantiate(Resources.Load<InteractInputBox>("Prefab/InputBox"));
            inputBox.transform.parent = transform;
            inputBox.transform.position =
                splinePath.transform.TransformPoint(
                    splinePath.Splines[0][0].Position);
            inputBox.SetConveyor(this);
            inputArea.interactables.Add(inputBox);
        }
    }
    protected virtual void Update()
    {
        if (inputAvailability)
            InputBox.SetIsActive(
            ConveyorItems.Count < MaxCapacity);

        if (!activation) return;

        var keys = ConveyorItems.Keys.ToArray();

        for (int i = keys.Length - 1; i >= 0; i--)
        {
            var item = keys[i];
            var index = conveyorItems[item].Index;

            conveyorItems[item].AddProgress(
                conveyorSpeed * Time.deltaTime);

            if (conveyorItems[item].Progress >=
                conveyorItems[item].SplineLength)
            {
                conveyorItems[item].SetProgress(
                    conveyorItems[item].SplineLength);

                HandleArrival(item);

                continue;
            }

            float t = conveyorItems[item].Progress /
                conveyorItems[item].SplineLength;

            var trans = item as MonoBehaviour;

            trans.transform.position =
                (Vector3)splinePath.Splines[index].EvaluatePosition(t);

            trans.transform.forward =
                splinePath.Splines[index].EvaluateTangent(t);
        }
    }
    protected virtual void HandleArrival(IConveyable item) { }
    public void SetActivation(bool value)
        => activation = value;
    public void SetMaxCapacity(int capacity)
        => maxCapacity = capacity;
    public void AddItem(IConveyable item, int index = 0)
    {
        if (conveyorItems.Count >= maxCapacity) return;
        conveyorItems.Add(item, new(SplinePath, index));
    }
    public async UniTask InputItem(IConveyable item, int index = 0)
    {
        var trans = item as MonoBehaviour;
        trans.transform.parent = transform;

        var collider = trans.GetComponent<Collider>();
        collider.enabled = true;

        await Util.LerpToTarget(
            trans.transform,
            SplinePath.transform.TransformPoint(SplinePath.Splines[index][0].Position),
            ((Quaternion)SplinePath.Splines[index][0].Rotation).eulerAngles);

        AddItem(item, index);
    }
    public void RemoveItem(IConveyable item)
    {
        conveyorItems.Remove(item);
        var interact = item as Interactable;

        if (inputAvailability)
            inputArea.interactables.Remove(interact);
        if (outputAvailability)
            outputArea.interactables.Remove(interact);
    }
}
