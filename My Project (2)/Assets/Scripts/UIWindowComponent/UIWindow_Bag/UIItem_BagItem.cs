using ConfigData;
using UnityEngine;
using UnityEngine.UI;

public class UIItem_BagItem : MonoBehaviour
{
    public Image imgIcon;

    private int itemId;
    private ItemConfig config;
    private RectTransform selfRectTrans;
    public void SetData(int _id) 
    {
        itemId = _id;
        config = ConfigLoader.GetConfigData<ItemConfig>(itemId);
        SetIcon(config.Icon);
    }
    private void SetIcon(string spriteName)
    {
        selfRectTrans??= GetComponent<RectTransform>();
        ResourceLoader.Load<Sprite>(spriteName, (sprite) =>
        {
            imgIcon.sprite = sprite;
            imgIcon.FitImageToRect(selfRectTrans);
        });
    }
}
