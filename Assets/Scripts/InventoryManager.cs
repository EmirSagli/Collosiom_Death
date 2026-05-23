using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class InventoryManager : MonoBehaviour
{
    public CharacterBase oyuncu;
    public GameObject envanterSlotPrefab;
    public Transform icerikPaneli;   

    public void EnvanteriGuncelle()
    {
        // 1. ADIM: ÝÇERÝÐÝ TAMAMEN BOÞALT
        // Önce hiyerarþideki tüm çocuklarý bir listeye alalým ki döngü karýþmasýn
        List<GameObject> eskiSlotlar = new List<GameObject>();
        foreach (Transform child in icerikPaneli)
        {
            eskiSlotlar.Add(child.gameObject);
        }

        // Listeyi kullanarak hepsini yok et
        foreach (GameObject obj in eskiSlotlar)
        {
            DestroyImmediate(obj); // Normal Destroy yerine Immediate daha sert ve hýzlý temizler
        }

        // 2. ADIM: LÝSTEYÝ YENÝDEN OLUÞTUR
        if (oyuncu != null && oyuncu.veri.envanter != null)
        {
            foreach (ItemData esya in oyuncu.veri.envanter)
            {
                GameObject yeniSlotObj = Instantiate(envanterSlotPrefab, icerikPaneli);
                InventorySlot slotScript = yeniSlotObj.GetComponent<InventorySlot>();

                if (slotScript != null)
                {
                    slotScript.SlotuKur(esya, this);
                }
            }
        }
    }
}