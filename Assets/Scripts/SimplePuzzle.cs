using UnityEngine;
using UnityEngine.EventSystems;
using System.Collections;

[RequireComponent(typeof(AudioSource))]
public class SimplePuzzle : MonoBehaviour, IPointerClickHandler
{
    [Header("1. Hubungkan Slot Visual (Urut 1-4)")]
    public GameObject[] pieceVisuals; 

    [Header("2. Cek Inventory (Wajib Diisi!)")]
    public GameObject navBackButton; // Tombol Back Hijau (Navigasi)
    public Sprite[] requiredItems;   // Masukkan 4 Gambar Inventory (Piece 1-4) disini

    [Header("3. Audio")]
    public AudioClip placeSound;     
    public AudioClip jumpscareSound; 

    [Header("4. Hasil Akhir")]
    public GameObject bloodyPhoto;   
    public GameObject blackOverlay;  
    public GameObject finishButton;  // Tombol Lanjut (Setelah Horor)
    public float horrorDuration = 2.0f;

    private int clickCount = 0;      
    private bool isLocked = false;
    private AudioSource mySpeaker;

    void Awake()
    {
        mySpeaker = GetComponent<AudioSource>();
        if(mySpeaker != null) {
            mySpeaker.playOnAwake = false;
            mySpeaker.spatialBlend = 0f; 
        }
    }

    // Fungsi ini jalan setiap kali objek Frame/CloseUp Dinyalakan (SetActive true)
    void OnEnable()
    {
        // 1. Reset Puzzle Visual (Biar bersih)
        clickCount = 0;
        isLocked = false;
        if(mySpeaker != null) mySpeaker.Stop();
        
        foreach(GameObject p in pieceVisuals) {
            if(p != null) p.SetActive(false);
        }
        if(finishButton != null) finishButton.SetActive(false);
        if(bloodyPhoto != null) bloodyPhoto.SetActive(false);
        if(blackOverlay != null) blackOverlay.SetActive(false);

        // 2. CEK INVENTORY UNTUK TOMBOL BACK
        CheckInventoryForBackButton();
    }

    void CheckInventoryForBackButton()
    {
        // Jika Tombol tidak ada atau Inventory belum siap, batalkan
        if (navBackButton == null) return;

        bool playerHasEverything = true;

        if (InventoryManager.Instance != null && requiredItems.Length > 0)
        {
            // Cek satu per satu apakah punya 4 kepingan?
            foreach (Sprite item in requiredItems)
            {
                if (!InventoryManager.Instance.CheckItem(item))
                {
                    playerHasEverything = false;
                    break; 
                }
            }
        }
        else
        {
            // Kalau tidak ada item yang dicek, anggap belum punya
            playerHasEverything = false; 
        }

        // --- LOGIKA UTAMA ---
        if (playerHasEverything)
        {
            // Punya semua -> Sembunyikan Tombol Back (Harus main)
            navBackButton.SetActive(false);
            Debug.Log("Punya 4 Keping -> Tombol Back HILANG.");
        }
        else
        {
            // Belum lengkap -> Munculkan Tombol Back (Boleh keluar)
            navBackButton.SetActive(true);
            Debug.Log("Belum Lengkap -> Tombol Back MUNCUL.");
        }
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (isLocked) return;

        // --- LOGIKA KLIK URUTAN (DEMO MODE) ---
        // Klik Frame -> Muncul Piece satu per satu
        if (clickCount < pieceVisuals.Length)
        {
            if (pieceVisuals[clickCount] != null)
            {
                pieceVisuals[clickCount].SetActive(true);
                if (mySpeaker != null && placeSound != null) mySpeaker.PlayOneShot(placeSound);
            }
            clickCount++; 
        }

        // --- JIKA SUDAH PENUH ---
        if (clickCount >= pieceVisuals.Length)
        {
            isLocked = true;
            if (mySpeaker != null && jumpscareSound != null)
            {
                mySpeaker.Stop();
                mySpeaker.PlayOneShot(jumpscareSound);
            }
            StartCoroutine(DoHorrorSequence());
        }
    }

    IEnumerator DoHorrorSequence()
    {
        yield return new WaitForSeconds(0.2f);

        // Matikan kepingan, nyalakan foto merah
        foreach (GameObject p in pieceVisuals) if(p != null) p.SetActive(false);
        
        if(bloodyPhoto != null) {
            bloodyPhoto.SetActive(true);
            SpriteRenderer sr = bloodyPhoto.GetComponent<SpriteRenderer>();
            if(sr != null) sr.sortingOrder = 50; // Paksa Layer Depan
        }

        // Efek Glitch
        Vector3 originalPos = bloodyPhoto.transform.localPosition;
        float timer = 0f;

        while (timer < horrorDuration)
        {
            float x = Random.Range(-5f, 5f);
            float y = Random.Range(-5f, 5f);
            bloodyPhoto.transform.localPosition = originalPos + new Vector3(x, y, 0);
            
            bool blink = Random.value > 0.2f;
            bloodyPhoto.SetActive(blink);

            if(blackOverlay != null) blackOverlay.SetActive(Random.value > 0.6f);

            yield return new WaitForSeconds(0.05f);
            timer += 0.05f;
        }

        // Selesai
        bloodyPhoto.transform.localPosition = originalPos;
        bloodyPhoto.SetActive(true);
        if(blackOverlay != null) blackOverlay.SetActive(false);
        
        // Munculkan Tombol Lanjut (Bedakan dengan Tombol Back Navigasi)
        if(finishButton != null) finishButton.SetActive(true);
        
        // Pastikan Tombol Back Navigasi mati (karena sudah selesai)
        if(navBackButton != null) navBackButton.SetActive(false);
    }
}