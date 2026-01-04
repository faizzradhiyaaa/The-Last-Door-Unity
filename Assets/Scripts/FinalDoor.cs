using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement; 
using UnityEngine.EventSystems;
using System.Collections; // <--- WAJIB ADA UNTUK 'IEnumerator'

public class FinalDoor : MonoBehaviour, IPointerClickHandler
{
    [Header("Syarat")]
    public Sprite keyNeeded; // Masukkan Sprite Kunci Emas

    [Header("Visual Pintu")]
    public GameObject doorClosed; // Masukkan objek Visual_Closed
    public GameObject doorOpen;   // Masukkan objek Visual_Open

    [Header("Ending UI")]
    public GameObject endScreenUI; // Panel Putih/Hitam (Ending)

    public void OnPointerClick(PointerEventData eventData)
    {
        // 1. Cek Kunci (Pastikan InventoryManager ada di scene ini)
        if (InventoryManager.Instance != null && InventoryManager.Instance.CheckItem(keyNeeded))
        {
            // Hapus Kunci dari tas
            InventoryManager.Instance.RemoveItem(keyNeeded);

            // Mulai Animasi Ending
            StartCoroutine(PlayEndingSequence());
        }
        else
        {
            Debug.Log("Pintu Terkunci. Butuh Kunci Emas.");
        }
    }

    IEnumerator PlayEndingSequence()
    {
        // STEP 1: Buka Pintu (Tukar Gambar)
        if (doorClosed != null) doorClosed.SetActive(false);
        if (doorOpen != null) doorOpen.SetActive(true);

        Debug.Log("Pintu Terbuka...");

        // STEP 2: Biarkan pemain melihat pintu terbuka sejenak (Dramatis)
        yield return new WaitForSeconds(1.5f); 

        // STEP 3: Munculkan Layar Putih/Hitam (Tamat)
        if (endScreenUI != null) 
        {
            endScreenUI.SetActive(true);
        }

        // STEP 4: Tunggu baca tulisan
        yield return new WaitForSeconds(4f);
        Debug.Log("GAME SELESAI");
        
        // Keluar Game
        Application.Quit(); 
    }
}