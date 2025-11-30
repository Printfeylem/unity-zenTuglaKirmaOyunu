using UnityEngine;

public class TuglaKontrol : MonoBehaviour
{
    
    public GameObject kirilmaEfektiPrefab; // Efekt kalýbýmýz
    public int puanDegeri = 10;            // Bu tuðla 10 puan versin

    void OnCollisionEnter2D(Collision2D carpisma)
    {
        // Bize çarpan "Top" mu?
        if (carpisma.gameObject.tag == "Top")
        {
            // 1. Atölye Þefi'ne (OyunYoneticisi) puaný eklemesini söyle
            OyunYoneticisi.instance.PuanEkle(puanDegeri);

            // 2. Kýrýlma efektini, tuðlanýn olduðu yerde oluþtur (Instantiate)
            Instantiate(kirilmaEfektiPrefab, transform.position, Quaternion.identity);

            OyunYoneticisi.instance.TuglaKirildi();

            // 3. Kendini yok et
            Destroy(gameObject);
        }
    }
}