using UnityEngine;
using TMPro; // TextMeshPro bileşenleri için
using System.Collections.Generic; // Listeler için
using UnityEngine.SceneManagement; // Sahne yönetimi için
using UnityEngine.UI; // UI Image bileşeni için

public class OyunYoneticisi : MonoBehaviour
{
    [Header("Ekran Panelleri")]
    public GameObject girisEkrani;
    public GameObject sinifSecimEkrani;
    public GameObject soruPaneli;
    public GameObject skorPaneli;

    [Header("Soru Elemanları")]
    public TextMeshProUGUI soruText;
    public TextMeshProUGUI puanText;
    public TextMeshProUGUI sureText;
    public TextMeshProUGUI comboText; // Combo sayısını gösterir
    public TextMeshProUGUI[] butonYazilari;

    [Header("Efekt Elemanları")]
    public Image flashImage; // Ekranın yeşil/kırmızı yanıp sönmesi için

    [Header("Skor Paneli Elemanları")]
    public TextMeshProUGUI skorPuanText;
    public TextMeshProUGUI enYuksekPuanText;
    public TextMeshProUGUI skorSinifText;
    public GameObject yeniRekorYazisi; // "YENİ REKOR!" yazan obje (Başta kapalı)

    private int puan = 0;
    private int comboSayisi = 0;
    private float kalanSure = 30f;
    private bool oyunDevamEdiyor = false;
    private string suankiDogruCevap;
    private int secilenSinif;

    void Start()
    {
        // Başlangıçta panellerin durumunu ayarla
        girisEkrani.SetActive(true);
        sinifSecimEkrani.SetActive(false);
        soruPaneli.SetActive(false);
        skorPaneli.SetActive(false);
        comboText.gameObject.SetActive(false);
        yeniRekorYazisi.SetActive(false); // Rekor yazısı başta kapalı
    }

    public void OynaButonunaBasildi()
    {
        girisEkrani.SetActive(false);
        sinifSecimEkrani.SetActive(true);
    }

    public void SinifSecildi(string sinif)
    {
        secilenSinif = int.Parse(sinif);
        puan = 0;
        comboSayisi = 0;
        kalanSure = 30f;
        puanText.text = "Puan: 0";
        comboText.text = "";
        sinifSecimEkrani.SetActive(false);
        soruPaneli.SetActive(true);
        oyunDevamEdiyor = true;
        YeniSoruUret();
    }

    void Update()
    {
        if (oyunDevamEdiyor)
        {
            if (kalanSure > 0)
            {
                kalanSure -= Time.deltaTime;
                sureText.text = "Süre: " + Mathf.Ceil(kalanSure).ToString();
            }
            else { OyunBitti(); }

            // Flash efekti sönümleme (Yavaşça şeffaflaşma)
            if (flashImage.color.a > 0)
            {
                var tempColor = flashImage.color;
                tempColor.a -= Time.deltaTime * 5f;
                flashImage.color = tempColor;
            }
        }
    }

    void YeniSoruUret()
    {
        int s1 = 0, s2 = 0, sonuc = 0;
        string islemText = "";

        // Sınıf seviyelerine göre matematik motoru
        if (secilenSinif == 1)
        {
            int tip = Random.Range(0, 2);
            s1 = Random.Range(1, 11); s2 = Random.Range(1, 10);
            if (tip == 0) { sonuc = s1 + s2; islemText = s1 + " + " + s2; }
            else { if (s1 < s2) { int t = s1; s1 = s2; s2 = t; } sonuc = s1 - s2; islemText = s1 + " - " + s2; }
        }
        else if (secilenSinif == 2)
        {
            int tip = Random.Range(0, 3);
            if (tip == 2) { s1 = Random.Range(2, 6); s2 = Random.Range(1, 10); sonuc = s1 * s2; islemText = s1 + " x " + s2; }
            else
            {
                s1 = Random.Range(10, 50); s2 = Random.Range(10, 50);
                if (tip == 0) { sonuc = s1 + s2; islemText = s1 + " + " + s2; }
                else { if (s1 < s2) { int t = s1; s1 = s2; s2 = t; } sonuc = s1 - s2; islemText = s1 + " - " + s2; }
            }
        }
        else if (secilenSinif == 3)
        {
            int tip = Random.Range(0, 4);
            if (tip == 3) { s2 = Random.Range(2, 10); sonuc = Random.Range(1, 11); s1 = sonuc * s2; islemText = s1 + " / " + s2; }
            else if (tip == 2) { s1 = Random.Range(2, 10); s2 = Random.Range(2, 10); sonuc = s1 * s2; islemText = s1 + " x " + s2; }
            else
            {
                s1 = Random.Range(10, 99); s2 = Random.Range(10, 99);
                if (tip == 0) { sonuc = s1 + s2; islemText = s1 + " + " + s2; }
                else { if (s1 < s2) { int t = s1; s1 = s2; s2 = t; } sonuc = s1 - s2; islemText = s1 + " - " + s2; }
            }
        }
        else // 4. Sınıf (İşlem önceliği ve güvenli çarpma)
        {
            int senaryo = Random.Range(0, 3);
            int a, b, c;
            switch (senaryo)
            {
                case 0:
                    a = Random.Range(10, 50); b = Random.Range(2, 10); c = Random.Range(2, 10);
                    sonuc = a + (b * c); islemText = a + " + (" + b + " x " + c + ")"; break;
                case 1:
                    c = Random.Range(2, 10); int fark = Random.Range(2, 11); b = Random.Range(5, 20); a = b + fark;
                    sonuc = (a - b) * c; islemText = "(" + a + " - " + b + ") x " + c; break;
                case 2:
                    int bolum = Random.Range(2, 10); c = Random.Range(2, 10);
                    int toplam = bolum * c; a = Random.Range(1, toplam); b = toplam - a;
                    sonuc = bolum; islemText = "(" + a + " + " + b + ") / " + c; break;
            }
        }

        // Şık Üretimi (Garantili Sistem)
        suankiDogruCevap = sonuc.ToString();
        soruText.text = islemText + " = ?";

        List<string> sList = new List<string>();
        sList.Add(suankiDogruCevap);

        while (sList.Count < 3)
        {
            int yanlisSapma = Random.Range(-10, 11);
            if (yanlisSapma == 0) yanlisSapma = 7;
            int yanlisDeger = sonuc + yanlisSapma;
            if (yanlisDeger < 0) yanlisDeger = Mathf.Abs(yanlisDeger) + 1;

            string yanlisStr = yanlisDeger.ToString();
            if (!sList.Contains(yanlisStr)) sList.Add(yanlisStr);
        }

        for (int i = 0; i < butonYazilari.Length; i++)
        {
            int rIndex = Random.Range(0, sList.Count);
            butonYazilari[i].text = sList[rIndex];
            sList.RemoveAt(rIndex);
        }
    }

    public void CevapVer(int index)
    {
        if (butonYazilari[index].text == suankiDogruCevap)
        {
            comboSayisi++;
            int bonus = comboSayisi >= 3 ? 5 : 0;
            puan += (10 + bonus);
            flashImage.color = new Color(0, 1, 0, 0.3f); // Yeşil flaş

            if (comboSayisi >= 2)
            {
                comboText.gameObject.SetActive(true);
                comboText.text = "COMBO X" + comboSayisi;
            }
        }
        else
        {
            comboSayisi = 0;
            puan -= 5;
            comboText.gameObject.SetActive(false);
            flashImage.color = new Color(1, 0, 0, 0.4f); // Kırmızı flaş
        }

        puanText.text = "Puan: " + puan;
        YeniSoruUret();
    }

    void OyunBitti()
    {
        oyunDevamEdiyor = false;
        soruPaneli.SetActive(false);
        skorPaneli.SetActive(true);
        comboText.gameObject.SetActive(false);

        string rekorAnahtari = "Rekor_" + secilenSinif;
        int eskiRekor = PlayerPrefs.GetInt(rekorAnahtari, 0);

        // REKOR KONTROLÜ
        if (puan > eskiRekor)
        {
            PlayerPrefs.SetInt(rekorAnahtari, puan); // Kaydet
            yeniRekorYazisi.SetActive(true); // "YENİ REKOR!" yazısını aç
            eskiRekor = puan; // Ekranda göstermek için güncelle
        }
        else
        {
            yeniRekorYazisi.SetActive(false); // Rekor kırılamadıysa yazıyı gizle
        }

        skorPuanText.text = "Puanın: " + puan;
        enYuksekPuanText.text = secilenSinif + ". Sınıfların Rekoru: " + eskiRekor;
        skorSinifText.text = "Seviye: " + secilenSinif + ". Sınıf";
    }

    public void YenidenBasla()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}