using UnityEngine;

// Exercise 37: buy and equip the shop items
public class DemoShop : MonoBehaviour
{
    [SerializeField] Shop shop;
    [SerializeField] ShopItem[] items;
    [SerializeField] SpriteRenderer arepa;
    [SerializeField] Color[] colors;

    void Start() { shop.OnChanged += Paint; Paint(); }

    void Paint()
    {
        string current = SaveManager.Instance.Data.currentSkin;
        for (int i = 0; i < items.Length; i++)
            if (items[i].id == current && i < colors.Length) arepa.color = colors[i];
    }

    void OnGUI()
    {
        var d = SaveManager.Instance.Data;
        DemoGui.Area(() =>
        {
            DemoGui.Label($"Coins: {d.coins}");
            if (DemoGui.Button("+100 coins (test cheat)")) d.coins += 100;
            foreach (var item in items)
            {
                if (d.currentSkin == item.id) DemoGui.Label($"{item.itemName} · equipped");
                else if (shop.Owns(item)) { if (DemoGui.Button($"Equip {item.itemName}")) shop.Equip(item); }
                else
                {
                    GUI.enabled = shop.CanBuy(item);
                    if (DemoGui.Button($"Buy {item.itemName} · {item.price}")) shop.Buy(item);
                    GUI.enabled = true;
                }
            }
        }, 0.45f);
    }
}
