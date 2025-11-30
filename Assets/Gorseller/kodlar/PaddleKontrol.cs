using UnityEngine;

public class PaddleKontrol : MonoBehaviour
{
    private float solLimit;
    private float sagLimit;
    private float yPozisyonu;

    void Start()
    {
        // Y pozisyonumuzu oyun baþlar baþlamaz kilitleyelim
        yPozisyonu = transform.position.y;

        
        // Kameranýn sol ve sað kenarlarýný dünya biriminde bul
        float solKenar = Camera.main.ViewportToWorldPoint(new Vector3(0, 0, 0)).x;
        float sagKenar = Camera.main.ViewportToWorldPoint(new Vector3(1, 0, 0)).x;

        // Paddle'ýn sprite'ýnýn geniþliðinin yarýsýný bul
        float paddleYariGenislik = GetComponent<SpriteRenderer>().bounds.size.x / 2f;

        // Limitleri ayarla
        solLimit = solKenar + paddleYariGenislik;
        sagLimit = sagKenar - paddleYariGenislik;
    }

    
    void OnMouseDrag()
    {
       
        Vector3 farePozisyonu = Input.mousePosition;
        Vector3 dunyaPozisyonu = Camera.main.ScreenToWorldPoint(farePozisyonu);

        // Paddle'ýn X pozisyonunu al
        float yeniX = dunyaPozisyonu.x;

     
        // Sýnýrlama (Clamping)
        yeniX = Mathf.Clamp(yeniX, solLimit, sagLimit);

        // Sýnýrlanmýþ pozisyonu uygula, Y'yi sabit tut
        transform.position = new Vector3(yeniX, yPozisyonu, 0);
    }
}
