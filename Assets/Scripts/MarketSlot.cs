using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class MarketSlot : MonoBehaviour
{
    public TextMeshProUGUI isimMetni;
    public TextMeshProUGUI fiyatMetni;
    public Button satinAlButonu;

    private ItemSO bagliEsya;
    private MarketManager marketManager;

    // Bu fonksiyonu MarketManager çaðýracak
    public void SlotuKur(ItemSO esya, MarketManager manager, int finalFiyat)
    {
        bagliEsya = esya;
        marketManager = manager;

        isimMetni.text = esya.esyaAdi;
        fiyatMetni.text = finalFiyat.ToString() + " Altýn";

        // Butona basýldýðýnda satýn alma fonksiyonunu çalýþtýr
        satinAlButonu.onClick.RemoveAllListeners(); // Önceki týklamalarý temizle
        satinAlButonu.onClick.AddListener(() => marketManager.EsyaSatinAl(bagliEsya));
    }
}