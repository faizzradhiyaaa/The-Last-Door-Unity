using UnityEngine;
using UnityEngine.EventSystems;

public class PuzzleSlot : MonoBehaviour, IPointerClickHandler
{
    [Header("Koneksi")]
    public PuzzleManager manager; // Hubungkan ke script Manager (Parent)

    private SpriteRenderer myImage;

    void Start()
    {
        myImage = GetComponent<SpriteRenderer>();

        // Cek apakah ada gambar yang lupa dimasukkan di Inspector?
        if (myImage.sprite == null)
        {
            Debug.LogError("PERINGATAN: Slot " + gameObject.name + " belum diisi gambar di Sprite Renderer (Inspector)!");
        }

        // Matikan gambar saat game mulai
        if (myImage != null) myImage.enabled = false;
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        // Jika gambar sudah muncul, abaikan klik
        if (myImage.enabled) return;

        // --- LOGIKA LANGSUNG TEMPEL (TANPA SYARAT) ---
        
        Debug.Log("Klik diterima di: " + gameObject.name + ". Memunculkan foto...");

        // 1. Nyalakan Gambar
        if (myImage != null) 
        {
            myImage.enabled = true;
        }

        // 2. Lapor ke Manager (Agar cek apakah sudah 4 keping?)
        if (manager != null) 
        {
            manager.CheckProgress();
        }
    }
}