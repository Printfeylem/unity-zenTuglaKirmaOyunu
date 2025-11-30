using UnityEngine;

public class TopKontrol : MonoBehaviour
{
    public float hiz = 8f; 
    private Rigidbody2D rb; // Top'un fiziksel bedeni

    // Awake, Start'tan bile önce, top YARATILDIĞI AN çalışır.

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    // "Şef"in (OyunYoneticisi) fırlatma komutu
    public void TopuFirlat()
    {
        // 1. Top donmuşsa (Kinematic ise) serbest bırak (Dynamic yap)
        rb.bodyType = RigidbodyType2D.Dynamic;

        // 2. Rastgele yönü hesapla
        float xYonu = Random.Range(0.2f, 1f);
        if (Random.Range(0, 2) == 1)
        {
            xYonu = -xYonu;
        }

        Vector2 yon = new Vector2(xYonu, 1f);

        // 3. Fırlat!
        rb.AddForce(yon.normalized * hiz, ForceMode2D.Impulse);
    }

    // Alt duvara çarptığında "Şef"e rapor ver
    void OnTriggerEnter2D(Collider2D digerObje)
    {
        if (digerObje.CompareTag("OyunBittiAlani"))
        {
            OyunYoneticisi.instance.TopDustu(gameObject);
        }
    }
}