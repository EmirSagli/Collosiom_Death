using UnityEngine;
using TMPro; // Metinler için

public class UIManager : MonoBehaviour
{
    [Header("Sistem Baðlantýlarý")]
    public CharacterBase oyuncuScripti;
    public MarketManager marketYoneticisi; // MarketManager'ý buraya sürükle

    [Header("UI Elemanlarý")]
    public TextMeshProUGUI altinMetni;

    [Header("Paneller")]
    public GameObject pazarPaneli;
    public GameObject anaMenuButonlari; // Arkadaki PAZAR, ARENA butonlarýný gizlemek için

    [Header("Envanter Sistemleri")]
    public GameObject envanterPaneli;
    public InventoryManager envanterYoneticisi;

    [Header("Demirci Sistemi")]
    public GameObject demirciPaneli;
    public DemirciManager demirciYoneticisi;

    void Update()
    {
        // Altýn miktarýný sürekli güncel tutar
        if (oyuncuScripti != null && altinMetni != null)
        {
            altinMetni.text = "Altýn: " + oyuncuScripti.veri.altin.ToString();
        }
    }

    // --- Panel Kontrol Fonksiyonlarý ---

    public void PazarPaneliniAc()
    {
        if (pazarPaneli != null)
        {
            pazarPaneli.SetActive(false);
            demirciPaneli.SetActive(false);
            pazarPaneli.SetActive(true); // Paneli aç

            if (anaMenuButonlari != null)
                anaMenuButonlari.SetActive(false); // Ana menüyü gizle (Görüntü kirliliði biter)

            // EN KRÝTÝK NOKTA: Paneli açarken pazarý oluþtur diyoruz
            if (marketYoneticisi != null)
            {
                marketYoneticisi.PazariOlustur();
            }
        }
    }

    public void PazarPaneliniKapat()
    {
        if (pazarPaneli != null)
        {
            pazarPaneli.SetActive(false); // Paneli kapat

            if (anaMenuButonlari != null)
                anaMenuButonlari.SetActive(true); // Ana menüyü geri getir
        }
    }
    public void EnvanterPaneliniAc()
    {
        pazarPaneli.SetActive(false);
        demirciPaneli.SetActive(false);
        envanterPaneli.SetActive(true);
        anaMenuButonlari.SetActive(false);

        // Yanlýþ olan ismi düzelttik ve gereksiz döngüyü sildik:
        if (envanterYoneticisi != null)
        {
            envanterYoneticisi.EnvanteriGuncelle();
        }
    }
    public void EnvanterPaneliniKapat()
    {
        envanterPaneli.SetActive(false);
        anaMenuButonlari.SetActive(true);
    }
    public void DemirciPaneliniAc()
    {
        if (demirciPaneli != null)
        {
            pazarPaneli.SetActive(false);
            demirciPaneli.SetActive(false);
            demirciPaneli.SetActive(true);
            anaMenuButonlari.SetActive(false);

            // Paneli açarken listeyi doldurmasý için DemirciManager'ý tetikliyoruz
            if (demirciYoneticisi != null)
            {
                demirciYoneticisi.DemirciyiAc();
            }
        }
    }

    public void DemirciPaneliniKapat()
    {
        if (demirciPaneli != null)
        {
            demirciPaneli.SetActive(false);
            anaMenuButonlari.SetActive(true);
        }
    }
}