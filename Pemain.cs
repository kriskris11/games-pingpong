using UnityEngine;

public class Pemain : MonoBehaviour
{
    public float kecepatan = 10f;
    
    // Centang variabel ini di Unity untuk Pemain 1 (Kiri)
    // Biarkan tidak dicentang untuk Pemain 2 (Kanan)
    public bool isPemain1; 

    private Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        float gerakY = 0f;

        // Jika ini Pemain 1, gunakan tombol W dan S
        if (isPemain1)
        {
            if (Input.GetKey(KeyCode.W)) gerakY = 1f;
            if (Input.GetKey(KeyCode.S)) gerakY = -1f;
        }
        // Jika ini Pemain 2, gunakan tombol Panah Atas dan Bawah
        else
        {
            if (Input.GetKey(KeyCode.UpArrow)) gerakY = 1f;
            if (Input.GetKey(KeyCode.DownArrow)) gerakY = -1f;
        }

        // Menggerakkan pemain ke atas/bawah
        rb.velocity = new Vector2(0, gerakY * kecepatan);
    }
}