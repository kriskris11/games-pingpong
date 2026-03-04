using UnityEngine;

public class Bola : MonoBehaviour
{
    public float kecepatan = 5f;
    private Rigidbody2D rb;
    
    [Header("Referensi Sistem")]
    public GameManager gameManager; 

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        MulaiGerak();
    }

    void MulaiGerak()
    {
        // Memberikan dorongan awal secara acak
        float arahX = Random.Range(0, 2) == 0 ? -1 : 1;
        float arahY = Random.Range(0, 2) == 0 ? -1 : 1;
        rb.velocity = new Vector2(arahX, arahY) * kecepatan;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Mengecek gawang mana yang tertabrak
        if (collision.gameObject.name == "gawang1") 
        {
            gameManager.TambahSkor(2); 
            ResetBola(); // Panggil fungsi reset, bukan hancurkan
        }
        else if (collision.gameObject.name == "gawang1 (1)") 
        {
            gameManager.TambahSkor(1); 
            ResetBola(); // Panggil fungsi reset, bukan hancurkan
        }
    }

    void ResetBola()
    {
        // 1. Pindahkan bola kembali ke tengah layar (koordinat 0,0,0)
        transform.position = Vector3.zero;
        
        // 2. Hentikan pergerakan bola saat ini
        rb.velocity = Vector2.zero;
        
        // 3. Panggil fungsi "MulaiGerak" lagi, tapi tunda selama 1 detik
        Invoke("MulaiGerak", 1f);
    }
}