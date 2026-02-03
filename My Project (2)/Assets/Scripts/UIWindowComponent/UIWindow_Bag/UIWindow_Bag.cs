using System.Collections.Generic;
using UnityEngine;

public class UIWindow_Bag : UIWindowComponentBase
{
    public BTRuntimeComponent bTRuntimeComp;
    public Transform itemView;
    private List<RectTransform> slotList = new();
    private void Start()
    {
        OnOpen();
    }
    protected override void Init()
    {
        base.Init();
        bTRuntimeComp.OnReceiveMsg_Enter("UIWindow_Bag_Init");
        foreach (Transform slot in itemView)
        {
            slotList.Add(slot.GetComponent<RectTransform>());
        }
    }
    protected override void Uninit()
    {
        slotList.Clear();
        base.Uninit();
    }
    public void OnItemSelect() 
    {
        bTRuntimeComp.OnReceiveMsg_Enter("UIWindow_Bag_ItemSelect");
    }
    public void OnItemUnselect()
    {
        bTRuntimeComp.OnReceiveMsg_Enter("UIWindow_Bag_ItemUnselect");
    }
}
