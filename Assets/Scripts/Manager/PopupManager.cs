using System.Collections.Generic;
using UnityEngine;
using static Enums;

public class PopupManager : MonoBehaviour
{
    private readonly Dictionary<Popups, Popup> popupList = new();

    private Stack<Popup> popupStack = null;
    private Popups peek = Popups.None;
    public Stack<Popup> PopupStack { get => popupStack; }
    public Popups Peek { get => peek; }
    public void Initialize()
    {
        popupStack = new();
        var parent = transform.GetChild(0);
        for (int i = 0; i < parent.childCount; i++)
        {
            var popup = parent.GetChild(i).GetComponent<Popup>();
            popupList.Add(popup.MyPopup, popup);
        }
    }
    public void Push(Popups popup)
    {
        if (peek == popup) return;
        popupList[popup].gameObject.SetActive(true);
        popupStack.Push(popupList[popup]);
        peek = popup;
    }
    public void Push(int index)
        => Push((Popups)index);
    public void Pop()
    {
        if (popupStack.Count == 0) return;
            popupStack.Pop().gameObject.SetActive(false);
        if (popupStack.Count > 0) peek = popupStack.Peek().MyPopup;
        else peek = Popups.None;
    }
    public void PopAll()
    {
        while (popupStack.Count > 0) Pop();
        peek = Popups.None;
    }

}
