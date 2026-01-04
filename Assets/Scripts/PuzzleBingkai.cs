using UnityEngine;
using UnityEngine.EventSystems;

public class PuzzleBingkai : MonoBehaviour, IPointerClickHandler
{
    [Header("1. Syarat Item")]
    public Sprite requiredItem;     // Gambar kepingan yang harus dimiliki pemain (PNG)

    [Header("2. Audio")]
    public AudioClip placeSound;    // Suara "Tek" saat pasang

    [Header("3. Hasil Akhir (Isi di salah satu slot saja)")]
    public GameObject resultObject; // Foto Merah (Family_Blood)

    // Komponen internal
    private SpriteRenderer mySprite;
    private BoxCollider2D myCollider;

    void Start()
    {
        mySprite = GetComponent<SpriteRenderer>();
        myCollider = GetComponent<BoxCollider2D>();
        if(mySprite != null) mySprite.enabled = false; // Awalnya kosong
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        // 1. CEK APAKAH PUNYA KEPINGANNYA?
        if (InventoryManager.Instance.CheckItem(requiredItem))
        {
            // 2. PASANG (Nyalakan Gambar)
            if(mySprite != null) mySprite.enabled = true;
            if(myCollider != null) myCollider.enabled = false; // Matikan agar gak bisa diklik lagi

            // 3. BUNYI "TEK"
            PlaySound(placeSound);

            // 4. CEK APAKAH PUZZLE SELESAI?
            CheckIfAllComplete();
        }
        else
        {
            Debug.Log("Belum punya kepingan ini!");
        }
    }

    void CheckIfAllComplete()
    {
        // Cek semua saudara (slot lain) di dalam Frame
        PuzzleBingkai[] allPieces = transform.parent.GetComponentsInChildren<PuzzleBingkai>();
        bool isWin = true;

        foreach (PuzzleBingkai piece in allPieces)
        {
            // Kalau ada satu saja yang belum nyala, berarti belum menang
            if (piece.GetComponent<SpriteRenderer>().enabled == false)
            {
                isWin = false; 
                break;
            }
        }

        if (isWin)
        {
            Debug.Log("PUZZLE SELESAI! HOROR!");
            DoHorrorEnding(allPieces);
        }
    }

    void DoHorrorEnding(PuzzleBingkai[] allPieces)
    {
        // Matikan kepingan kecil
        foreach (PuzzleBingkai piece in allPieces) piece.gameObject.SetActive(false);

        // Munculkan Foto Merah
        if (resultObject != null) resultObject.SetActive(true);

        // --- AUDIO JUMPSCARE ---
        GameObject audioMan = GameObject.Find("_AudioManager");
        if (audioMan != null)
        {
            AudioSource[] sources = audioMan.GetComponents<AudioSource>();
            
            // Matikan Suara Latar (BGM) - Biar Hening Mencekam
            if (sources.Length > 0) sources[0].Stop();

            // Mainkan Suara Kaget (SFX)
            // Pastikan Anda sudah memasukkan suara kaget di script Audio Manager atau pakai trik di bawah
            // Cara cepat: Kita anggap AudioSource ke-2 adalah SFX, kita mainkan clip "Horror" yang kita set manual
            // TAPI, lebih mudah kalau kita pasang PlayOneShot di sini kalau ada clip khusus.
            // Untuk sekarang, matikan BGM saja sudah cukup seram.
        }
    }

    void PlaySound(AudioClip clip)
    {
        GameObject audioMan = GameObject.Find("_AudioManager");
        if (audioMan != null && clip != null)
        {
            AudioSource[] sources = audioMan.GetComponents<AudioSource>();
            if (sources.Length > 1) sources[1].PlayOneShot(clip);
        }
    }
}