using System;
using UnityEngine;

public class Enums
{
    public enum DeliveryCity
    {
        None,
        Ulsan,
        Icheon,
        Yongsan,
    }
    public enum BoxSize
    {
        None,
        Small,
        Big,
        Long,
    }
    public enum PackagingCondition
    {
        Good,
        Bad
    }
    public enum Popups
    {
        None,
        Menu,
        Option,
        Quit,
        Start,
        GameOver,
        RoundSummary
    }
    public enum SoundType
    {
        Master,
        BGM,
        SFX,
        UI
    }
    public enum ConveyorType
    {
        Store,
        Defect,
        Packaging,
        Invoice,
        Shipment_Ulsan,
        Shipment_Icheon,
        Shipment_Yongsan
    }
}
