using UnityEngine;

[CreateAssetMenu(fileName = "Item", menuName = "My Game/Shop Item")]
public class ShopItem : ScriptableObject
{
    public string id;
    public string itemName;
    public int price;
    public Sprite sprite;
}
