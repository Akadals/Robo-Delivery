using Cysharp.Threading.Tasks;
using System;
using System.Collections.Generic;
using UnityEngine;
using static Enums;

public interface IPoolable
{
    public GameObject PoolObject { get; }
}
public interface IConveyable
{
    public ConveyorSystemBase CurrentConveyor { get; }
    
    public void SetCurrentConveyor(ConveyorSystemBase currentConveyor);
}
[Serializable]
public class ProductInfo
{
    [SerializeField, ReadOnly] private int           price           = 0;
    [SerializeField, ReadOnly] private bool          isDefect        = false;
    [SerializeField, ReadOnly] private DeliveryCity  deliveryCity    = DeliveryCity.None;
    [SerializeField, ReadOnly] private BoxSize       boxSize         = BoxSize.None;

    public int           Price           { get => price; }
    public bool          IsDefect        { get => isDefect; }
    public DeliveryCity  DeliveryCity    { get => deliveryCity; }
    public BoxSize       BoxSize         { get => boxSize; }

    public ProductInfo(int price, bool isDefect, DeliveryCity deliveryCity, BoxSize boxSize)
    {
        this.price = price;
        this.isDefect = isDefect;
        this.deliveryCity = deliveryCity;
        this.boxSize = boxSize;
    }
}

public class Util : MonoBehaviour
{

    [Serializable]
    public class ObjectPool<TKey, TValue>
        where TKey : IPoolable
        where TValue : MonoBehaviour
    {
        private readonly Dictionary<TKey, Queue<TValue>> pool = new();
        public ObjectPool(List<TKey> keys, int poolSizePerValue)
        {
            foreach (var key in keys) pool.Add(key, new());

            foreach (var item in pool.Keys)
            {
                for (int i = 0; i < poolSizePerValue; i++)
                {
                    var obj = Instantiate(item.PoolObject);
                    var value = obj.AddComponent<TValue>();

                    pool[item].Enqueue(value);

                    obj.transform.parent = Shared.instance.transform;
                    obj.transform.position = Vector3.zero;
                    obj.SetActive(false);
                }
            }
        }
        public TValue Dequeue(TKey key)
        {
            if (pool[key].Count > 0)
            {
                pool[key].Peek().gameObject.SetActive(true);
                return pool[key].Dequeue();
            }

            var obj = Instantiate(key.PoolObject);
            var value = obj.AddComponent<TValue>();
            return value;
        }
        public void Enqueue(TKey key, TValue value)
        {
            value.gameObject.SetActive(false);
            value.transform.parent = Shared.instance.transform;
            value.transform.position = Vector3.zero;
            pool[key].Enqueue(value);
        }
    }
    public static async UniTask LerpToTarget(
        Transform obj,
        Vector3 targetPos,
        Vector3 targetRot,
        float duration = 0.5f,
        bool isLocal = true)
    {
        float elapsed = 0f;

        Vector3 startPos = isLocal ? obj.localPosition : obj.position;
        Quaternion startRot = isLocal ? obj.localRotation : obj.rotation;

        Quaternion rot = Quaternion.Euler(targetRot);

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;

            float t = elapsed / duration;


            if (isLocal)
                obj.SetLocalPositionAndRotation(
                Vector3.Lerp(startPos, targetPos, t),
                Quaternion.Slerp(startRot, rot, t));
            else
                obj.SetPositionAndRotation(
                Vector3.Lerp(startPos, targetPos, t),
                Quaternion.Slerp(startRot, rot, t));
            await UniTask.Yield();
        }

        if (isLocal) obj.SetLocalPositionAndRotation(targetPos, rot);
        else obj.SetPositionAndRotation(targetPos, rot);
    }
}
