using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "Yeni Sehir", menuName = "Collosium/Sehir")]
public class CitySO : ScriptableObject
{
    public string sehirAdi;
    [TextArea] public string sehirAciklamasi;

    [Header("Ekonomi")]
    public float fiyatCarpani = 1.0f; // Bazý þehirler daha pahalý olabilir

    [Header("Mekanlar")]
    public bool pazarVarMi = true;
    public bool kolePazariVarMi;
    public bool demirciVarMi;
    public bool doktorVarMi;
}