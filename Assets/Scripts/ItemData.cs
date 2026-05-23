using UnityEngine;

[System.Serializable]
public class ItemData
{
    public string instanceID;
    public ItemSO itemBase;
    public int mevcutDayaniklilik;

    public ItemData(ItemSO baseItem)
    {
        itemBase = baseItem;
        mevcutDayaniklilik = baseItem.baslangicDayanikliligi;
        instanceID = baseItem.esyaAdi + "_" + System.Guid.NewGuid().ToString().Substring(0, 5);
    }
}