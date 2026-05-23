using TMPro; // Unity 6'da da TMP vazgeçilmezimiz
using UnityEngine;
using UnityEngine.UI; // Butonlar hala buradan geliyor

public class TamirSlot : MonoBehaviour
{
    [Header("UI Bileþenleri")]
    // TextMeshProUGUI yerine TMP_Text kullanmak daha esnektir, hatayý önler
    public TMP_Text isimText;
    public TMP_Text maliyetText;
    public Button tamirEtButonu;

    public void SlotuKur(ItemData esya, DemirciManager manager)
    {
        isimText.text = esya.itemBase.esyaAdi;

        int eksik = esya.itemBase.maxDayaniklilik - esya.mevcutDayaniklilik;
        int maliyet = eksik * 5;

        maliyetText.text = maliyet + " Altýn";
        bool tamireIhtiyacVarMi = esya.mevcutDayaniklilik < esya.itemBase.maxDayaniklilik;
        GetComponentInChildren<UnityEngine.UI.Button>().interactable = tamireIhtiyacVarMi;
        

        tamirEtButonu.onClick.RemoveAllListeners();
        tamirEtButonu.onClick.AddListener(() => {
            // Tamir fonksiyonuna artýk 'veri'yi gönderiyoruz
            manager.EsyaTamirEt(esya);
        });
    }
}