using UnityEngine;
using System.IO;
using System.Collections.Generic; // Listeler için zorunlu

public class CharacterBase : MonoBehaviour
{
    // Verileri paketlemek için kullanýlan sýnýf
    [System.Serializable]
    public class CharacterData
    {
        [Header("Kimlik ve Ekonomi")]
        public string karakterAdi = "Adsiz Gladyatör";
        public int altin = 100;
        public int seviye = 1;
        public float mevcutXp = 0;

        [Header("Ana Statlar")]
        public int guc = 5;
        public int can = 5;
        public int dayaniklilik = 5;
        public int ceviklik = 5;
        public int zeka = 5;
        public int karizma = 5;
        public int sans = 5;

        [Header("Dinamik Degerler")]
        public float mevcutCan;
        public float mevcutEnerji;
        public int mirasPuani;

        [Header("Envanter ve Yoldaslar")]
        public List<ItemData> envanter = new List<ItemData>();
        public List<SlaveSO> yoldaslar = new List<SlaveSO>();
        public ItemData kusanilmisSilah; // <-- TAM OLARAK BU SATIRI EKLE
    }

    public CharacterData veri = new CharacterData();
    private string savePath;

    void Awake()
    {
        // Kayýt dosyasýnýn yolu
        savePath = Application.persistentDataPath + "/karakter_kayit.json";
        VeriyiYukle();
    }

    void Start()
    {
        StatlariHesapla();
    }

    // Statlara göre max can ve enerji hesaplama
    public void StatlariHesapla()
    {
        veri.mevcutCan = veri.can * 10f;
        veri.mevcutEnerji = veri.dayaniklilik * 5f;
        Debug.Log(veri.karakterAdi + " Statlari Guncellendi. Can: " + veri.mevcutCan);
    }

    // PAZAR MEKANÝÐÝ: Eþya Satýn Alma
    public bool EsyaSatinal(ItemSO yeniEsya, float sehirCarpani)
    {
        int finalFiyat = yeniEsya.FiyatHesapla(veri.zeka, sehirCarpani);

        if (veri.altin >= finalFiyat)
        {
            veri.altin -= finalFiyat;

            ItemData yeniVeri = new ItemData(yeniEsya);
            veri.envanter.Add(yeniVeri);

            VeriyiKaydet();
            Debug.Log(yeniEsya.esyaAdi + " satýn alýndý! Kalan Altýn: " + veri.altin);
            return true;
        } // IF BURADA BÝTÝYOR
        else
        {
            Debug.LogWarning("Yeterli altýnýn yok!");
            return false;
        }
    } 

    [ContextMenu("Kaydet")]
    public void VeriyiKaydet()
    {
        string json = JsonUtility.ToJson(veri, true); // 'true' parametresi JSON'ý okunabilir (pretty print) yapar
        File.WriteAllText(savePath, json);
        Debug.Log("Oyun Kaydedildi: " + savePath);
    }
    public void SilahKusan(ItemData yeniSilahVerisi)
    {
        // Artýk sadece 'Kýsa Kýlýç' deðil, 'ID'si X olan Kýsa Kýlýç'ý kuþanýyoruz
        veri.kusanilmisSilah = yeniSilahVerisi;

        StatlariHesapla();
        VeriyiKaydet();
        Debug.Log(yeniSilahVerisi.itemBase.esyaAdi + " (ID: " + yeniSilahVerisi.instanceID + ") kuþandýn!");
    }

    [ContextMenu("Yukle")]
    public void VeriyiYukle()
    {
        if (File.Exists(savePath))
        {
            string json = File.ReadAllText(savePath);
            veri = JsonUtility.FromJson<CharacterData>(json);
            Debug.Log("Oyun Yuklendi!");
        }
        else
        {
            Debug.LogWarning("Kayit dosyasi bulunamadi.");
        }
    }
}