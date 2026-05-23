using UnityEngine;
using System.Collections.Generic;

public class MarketManager : MonoBehaviour
{
    public CharacterBase oyuncu;
    public GameObject esyaSlotPrefab;
    public Transform icerikPaneli;

    public List<ItemSO> satilacakEsyalar = new List<ItemSO>();

    void Start()
    {
        PazariOlustur();
    }

    public void PazariOlustur()
    {
        // Önce eski slotlarý temizle
        foreach (Transform child in icerikPaneli) { Destroy(child.gameObject); }

        foreach (ItemSO esya in satilacakEsyalar)
        {
            GameObject yeniSlot = Instantiate(esyaSlotPrefab, icerikPaneli);
            MarketSlot slotScript = yeniSlot.GetComponent<MarketSlot>();

            // Zeka puanýna göre fiyat hesapla (oyuncu.veri üzerinden ulaþýyoruz)
            int finalFiyat = esya.FiyatHesapla(oyuncu.veri.zeka, 1.0f);

            slotScript.SlotuKur(esya, this, finalFiyat);
        }
    }

    public void EsyaSatinAl(ItemSO esya)
    {
        bool basarili = oyuncu.EsyaSatinal(esya, 1.0f);

        if (basarili)
        {
            Debug.Log("Satýn alým baþarýlý!");
            PazariOlustur(); // Listeyi yenile
        }
    }
}