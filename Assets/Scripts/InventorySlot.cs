using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class InventorySlot : MonoBehaviour
{
    public TextMeshProUGUI isimText;
    public TextMeshProUGUI durumText;
    public Button kusanButonu;
    public TextMeshProUGUI butonText;
    private bool isEnchanted = false; 

    [Header("Görsel Ayarlar")]
    public Image ikonResmi;   
    public Image cerceveResmi;

    public void SlotuKur(ItemData esya, InventoryManager yonetici)
    {
        isimText.text = esya.itemBase.esyaAdi;
        durumText.text = esya.mevcutDayaniklilik + "/" + esya.itemBase.maxDayaniklilik;

        if (ikonResmi != null) ikonResmi.sprite = esya.itemBase.icon;

        if (cerceveResmi != null)
        {
            isEnchanted = false; // Önce sýfýrla

            switch (esya.itemBase.nadirlik)
            {
                case ItemRarity.Common: cerceveResmi.color = Color.white; break;
                case ItemRarity.Uncommon: cerceveResmi.color = Color.green; break;
                case ItemRarity.Rare: cerceveResmi.color = Color.blue; break;
                case ItemRarity.Epic: cerceveResmi.color = new Color(0.5f, 0f, 0.5f); break;
                case ItemRarity.Legendary: cerceveResmi.color = new Color(1f, 0.5f, 0f); break;
                case ItemRarity.Enchanted: isEnchanted = true; break; // Efekti aç
            }
        }

        kusanButonu.onClick.RemoveAllListeners();
        kusanButonu.onClick.AddListener(() => {
            yonetici.oyuncu.SilahKusan(esya);
            yonetici.EnvanteriGuncelle(); ;
        });
        // SlotuKur içindeki buton textini güncellemek için:
        if (yonetici.oyuncu.veri.kusanilmisSilah != null && yonetici.oyuncu.veri.kusanilmisSilah.instanceID == esya.instanceID)
        {
            // Eðer bu eþya zaten kuþatýlmýþsa
            butonText.text = "KUÞANDIN";
            kusanButonu.interactable = false; // Butonu týklanmaz yap
        }
        else
        {
            butonText.text = "KUÞAN";
            kusanButonu.interactable = true;
        }
        void Update()
        {
            if (isEnchanted && cerceveResmi != null)
            {
                // Zaman geçtikçe rengin tonunu (Hue) deðiþtiriyoruz (RGB Döngüsü)
                cerceveResmi.color = Color.HSVToRGB(Mathf.PingPong(Time.time * 0.5f, 1), 1, 1);
            }
        }
    }
}