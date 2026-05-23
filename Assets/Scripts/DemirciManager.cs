using UnityEngine;
using System.Collections.Generic;

public class DemirciManager : MonoBehaviour
{
    public CharacterBase oyuncu;
    public GameObject tamirSlotPrefab; // Demirci için yaptýðýn yeni slot prefabý
    public Transform icerikPaneli; // Scroll View içindeki Content

    public void DemirciyiAc()
    {
        // Temizlik
        foreach (Transform child in icerikPaneli) { Destroy(child.gameObject); }

        // Envanterdeki her eþyaya bak
        foreach (ItemData esya in oyuncu.veri.envanter)
        {
            // Eðer eþya tamir edilebilirse (Yumruk deðilse ve caný azsa)
            GameObject yeniSlot = Instantiate(tamirSlotPrefab, icerikPaneli);
            yeniSlot.GetComponent<TamirSlot>().SlotuKur(esya, this);
        }
    }

    public void EsyaTamirEt(ItemData esya)
    {
        // 1. Maliyeti hesapla (Örn: Eksik her puan için 2 altýn)
        int eksikDayaniklilik = esya.itemBase.maxDayaniklilik - esya.mevcutDayaniklilik;
        int tamirMaliyeti = eksikDayaniklilik * 5; // Buradaki '2' rakamýný istediðin bedelle deðiþtirebilirsin

        // 2. Parasý yetiyor mu bak
        if (oyuncu.veri.altin >= tamirMaliyeti)
        {
            oyuncu.veri.altin -= tamirMaliyeti; // Sabit 20 yerine hesaplanan maliyeti düþüyoruz
            esya.mevcutDayaniklilik = esya.itemBase.maxDayaniklilik;

            oyuncu.VeriyiKaydet();
            DemirciyiAc(); // Arayüzü tazele
            Debug.Log(esya.itemBase.esyaAdi + " tamir edildi. Bedel: " + tamirMaliyeti);
        }
        else
        {
            Debug.LogWarning("Yetersiz altýn!");
        }
    }
}