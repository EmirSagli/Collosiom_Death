using UnityEngine;

public enum ItemRarity
{
    Common,    // Yaygýn (Beyaz)
    Uncommon,  // Sýradýþý (Yeþil)
    Rare,      // Nadir (Mavi)
    Epic,      // Destansý (Mor)
    Legendary,  // Efsanevi (Turuncu)
    Enchanted   //Efsunlu(Rengarenk)
}

[CreateAssetMenu(fileName = "Yeni Esya", menuName = "Collosium/Esya")]
public class ItemSO : ScriptableObject
{
    public string esyaAdi;
    public Sprite icon;
    public ItemRarity nadirlik;
    public int temelFiyat;
    public int maxDayaniklilik;
    public int mevcutDayaniklilik;
    [Tooltip("Eþya alýndýðýnda sahip olacaðý ilk dayanýklýlýk miktarý.")]
    public int baslangicDayanikliligi;

    // Fiyat hesaplama fonksiyonu
    public int FiyatHesapla(int zekaStat, float sehirCarpani)
    {
        // Örnek: Zeka arttýkça fiyat %1 düþer
        float indirim = zekaStat * 0.01f;
        int sonFiyat = Mathf.RoundToInt(temelFiyat * sehirCarpani * (1 - indirim));
        return sonFiyat;
    }
}