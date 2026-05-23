using UnityEngine;

[CreateAssetMenu(fileName = "Yeni Kole", menuName = "Collosium/Kole")]
public class SlaveSO : ScriptableObject
{
    public string koleAdi;
    public int satisFiyati;

    // Karakterle ayný stat yapýsýný buraya da koyuyoruz
    public CharacterBase.CharacterData koleStatlari;

    [Header("Görünürlük")]
    public Sprite koleIkonu; // Pazarda nasýl göründüðü
}