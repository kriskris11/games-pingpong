using UnityEngine;
using TMPro; // Kita perlu menambahkan ini untuk memanipulasi TextMeshPro

public class GameManager : MonoBehaviour
{
    // Variabel untuk menyimpan angka skor
    public int skorPemain1 = 0;
    public int skorPemain2 = 0;

    [Header("Referensi UI Teks")]
    public TextMeshProUGUI teksSkor1; // Slot untuk teks sebelah kiri
    public TextMeshProUGUI teksSkor2; // Slot untuk teks sebelah kanan

    void Start()
    {
        // Memastikan teks menunjukkan angka 0 saat game baru dimulai
        PerbaruiLayarSkor();
    }

    // Fungsi ini dipanggil oleh bola saat mengenai gawang
    public void TambahSkor(int pemain)
    {
        if (pemain == 1)
        {
            skorPemain1++;
        }
        else if (pemain == 2)
        {
            skorPemain2++;
        }
        
        // Memperbarui tampilan angka di layar
        PerbaruiLayarSkor();
    }

    void PerbaruiLayarSkor()
    {
        // Mencegah error jika teks belum dimasukkan ke Unity
        if (teksSkor1 != null && teksSkor2 != null)
        {
            teksSkor1.text = skorPemain1.ToString();
            teksSkor2.text = skorPemain2.ToString();
        }
    }
}