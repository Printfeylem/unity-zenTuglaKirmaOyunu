using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class OyunYoneticisi : MonoBehaviour
{
    // --- SKOR AYARLARI ---
    [Header("Skor Ayarlarý")]
    public TextMeshProUGUI skorMetni;
    private int toplamSkor;

    // --- SÜRE AYARLARI ---
    [Header("Süre Ayarlarý")]
    public TextMeshProUGUI sureMetni;
    public float oyunSuresi = 90f;
    private bool oyunBittiMi = false; // <-- Oyunun bittiðini kontrol etmek için yeni deðiþken
    private bool oyunBasladiMi = false;

    // --- DURDURMA MENÜSÜ ---
    [Header("Durdurma Menüsü")]
    public GameObject durdurmaMenusuPaneli;
    private bool oyunDurdu = false;

    // --- YENÝ OYUN BÝTTÝ MENÜSÜ ---
    [Header("Oyun Bitti Menüsü")]
    public GameObject oyunBittiPaneli;
    public TextMeshProUGUI finalSkorMetni;

    // --- OYUN BAÞLANGIÇ & TOP ---
    [Header("Oyun Baþlangýç Ayarlarý")]
    public GameObject topPrefab; // Topun kalýbý (Prefab)
    public Transform topBaslangicNoktasi; // Topun doðacaðý yer
    public GameObject baslatButonuObjesi;

    // --- SEVÝYE & TUÐLA AYARLARI ---
    [Header("Tuðla Ayarlarý")]
    public GameObject tuglaPrefab; // Tuðlanýn kalýbý
    private int mevcutTuglaSayisi;

    // --- Singleton (Þef'e kolay eriþim) ---
    public static OyunYoneticisi instance;

    void Awake()
    {
        if (instance == null) instance = this;
    }

    void Start()
    {
        Time.timeScale = 1f; // Zamanýn aktýðýndan emin ol
        oyunDurdu = false;
        oyunBasladiMi = false;
        oyunBittiMi = false;

        // Panelleri gizle (Baþlangýçta kapalý olmalýlar)
        durdurmaMenusuPaneli.SetActive(false);
        oyunBittiPaneli.SetActive(false);

        // Skoru ve Süreyi ayarla
        toplamSkor = 0;
        skorMetni.text = "SKOR: " + toplamSkor;
        sureMetni.text = "SÜRE: " + (int)oyunSuresi;

        YeniSeviyeOlustur(); // Ýlk tuðla sýrasýný oluþtur
        YeniTopHazirla(true); // <-- Topu "Baþlat" butonuna hazýrla
    }

    void Update()
    {
        // Oyun bittiyse, hiçbir þeyi güncelleme
        if (oyunBittiMi) return;

        // ESC tuþu ile durdurma
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            DurdurmaIsleminiDegistir();
        }

        // Oyun baþlamadýysa veya durduysa, zamanlayýcýyý çalýþtýrma
        if (!oyunBasladiMi || oyunDurdu)
        {
            return;
        }

        // --- ZAMANLAYICI ---
        if (oyunSuresi > 0)
        {
            oyunSuresi -= Time.deltaTime;
            sureMetni.text = "SÜRE: " + Mathf.CeilToInt(oyunSuresi);
        }
        else
        {
            // Süre bitti!
            OyunBitti();
        }
    }

    // --- OYUN AKIÞI FONKSÝYONLARI ---

    public void OyunuBaslat(TopKontrol firlatilacakTop)
    {
        if (!oyunBasladiMi)
        {
            oyunBasladiMi = true; // Zamanlayýcý baþlasýn!
        }

        baslatButonuObjesi.SetActive(false);
        firlatilacakTop.TopuFirlat();
    }

    public void TopDustu(GameObject dusenTop)
    {
        Destroy(dusenTop);

        // Süre bitmediyse, 1 saniye sonra "Sürekli Akýþ" topunu hazýrla
        if (!oyunBittiMi)
        {
            Invoke("YeniTopHazirla_OtomatikFirlat", 1f);
        }
    }

    // Bu, "BAÞLAT" butonuna hazýr top oluþturur
    void YeniTopHazirla(bool baslatButonuGerekli)
    {
        GameObject yeniTop = Instantiate(topPrefab, topBaslangicNoktasi.position, Quaternion.identity);
        TopKontrol topScripti = yeniTop.GetComponent<TopKontrol>();

        if (baslatButonuGerekli)
        {
            // Bu topun fýrlatýlmasý için "Þef"e ve "Baþlat" butonuna ihtiyacý var
            baslatButonuObjesi.SetActive(true);

            // Baþlat butonunun OnClick()'ini bu YENÝ top ile güncelle
            UnityEngine.UI.Button baslatButonu = baslatButonuObjesi.GetComponent<UnityEngine.UI.Button>();
            baslatButonu.onClick.RemoveAllListeners(); // Eski topun baðlantýsýný kes
            baslatButonu.onClick.AddListener(() => OyunuBaslat(topScripti)); // Yeni topu baðla
        }
    }

    // Bu, "Sürekli Akýþ" topunu oluþturur ve OTOMATÝK fýrlatýr
    void YeniTopHazirla_OtomatikFirlat()
    {
        if (oyunBittiMi) return; // Top tam düþerken süre bittiyse yeni top yaratma

        GameObject yeniTop = Instantiate(topPrefab, topBaslangicNoktasi.position, Quaternion.identity);
        yeniTop.GetComponent<TopKontrol>().TopuFirlat(); // Yarat ve hemen fýrlat
    }


    void OyunBitti()
    {
        oyunBittiMi = true; // Oyun bitti bayraðýný kaldýr
        oyunSuresi = 0;
        sureMetni.text = "OYUN BÝTTÝ";
        Time.timeScale = 0f; // Oyunu dondur

        // "Oyun Bitti" panelini göster
        oyunBittiPaneli.SetActive(true);
        // "Durdurma" panelini deðil, YENÝ paneli açýyoruz
        finalSkorMetni.text = "SÜRE BÝTTÝ!\nSKOR: " + toplamSkor;
    }

    // --- PUAN VE TUÐLA FONKSÝYONLARI ---

    public void PuanEkle(int puan)
    {
        toplamSkor = toplamSkor + puan;
        skorMetni.text = "SKOR: " + toplamSkor;
    }

    public void TuglaKirildi()
    {
        mevcutTuglaSayisi--;

        if (mevcutTuglaSayisi <= 0)
        {
            // Sahnedeki tüm tuðlalar bitti, yenisini oluþtur
            YeniSeviyeOlustur();
        }
    }

    void YeniSeviyeOlustur()
    {
        // 8'lik tek sýra
        Vector3 baslangicPozisyonu = new Vector3(-7f, 4f, 0f);
        int sutunSayisi = 8;
        float aralikX = 2f;
        mevcutTuglaSayisi = sutunSayisi;

        for (int x = 0; x < sutunSayisi; x++)
        {
            Vector3 pozisyon = new Vector3(baslangicPozisyonu.x + (x * aralikX), baslangicPozisyonu.y, 0f);
            Instantiate(tuglaPrefab, pozisyon, Quaternion.identity);
        }
    }

    // --- MENÜ FONKSÝYONLARI ---

    public void DurdurmaIsleminiDegistir()
    {
        // Oyun bittiyse (süre dolduysa) durdurma menüsü çalýþmasýn
        if (oyunBittiMi) return;

        oyunDurdu = !oyunDurdu;
        durdurmaMenusuPaneli.SetActive(oyunDurdu);
        Time.timeScale = oyunDurdu ? 0f : 1f;
    }

    public void AnaMenuyeDon()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("ana_menu");
    }

    // "Oyun Bitti" panelindeki "Yeniden Oyna" butonu için
    public void YenidenBasla()
    {
        Time.timeScale = 1f;
        // Mevcut sahneyi yeniden yükle
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}