using System;
using UnityEngine;

public class Shop : MonoBehaviour
{
    public event Action OnChanged;
    SaveData D => SaveManager.Instance.Data;

    public bool Owns(ShopItem item) => D.skins.Contains(item.id);
    public bool CanBuy(ShopItem item) =>
        !Owns(item) && D.coins >= item.price;

    public bool Buy(ShopItem item)
    {
        if (!CanBuy(item)) return false;
        D.coins -= item.price;
        D.skins.Add(item.id);
        SaveManager.Instance.Save();
        OnChanged?.Invoke();
        return true;
    }

    public void Equip(ShopItem item)
    {
        if (!Owns(item)) return;
        D.currentSkin = item.id;
        SaveManager.Instance.Save();
        OnChanged?.Invoke();
    }
}
