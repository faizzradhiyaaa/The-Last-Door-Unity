using UnityEngine;
using UnityEngine.InputSystem; // Tetap pakai Input System

public class GameController : MonoBehaviour
{
    void Update()
    {
        // Deteksi Klik Kiri Mouse (New Input System)
        if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
        {
            Vector2 mousePos = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());
            RaycastHit2D hit = Physics2D.Raycast(mousePos, Vector2.zero);

            if (hit.collider != null)
            {
                Interactable benda = hit.collider.GetComponent<Interactable>();
                
                if (benda != null)
                {
                    JalankanInteraksi(benda);
                }
            }
        }
    }

    void JalankanInteraksi(Interactable benda)
    {
        // =================================================================
        // PERBAIKAN UTAMA: CEK DAN JALANKAN EVENT (CUTSCENE) DULUAN!
        // =================================================================
        // Sebelum melakukan logika lain, kita cek apakah benda ini punya 
        // Event tambahan (seperti Cutscene) di Inspector?
        if (benda.onClickEvent != null)
        {
            Debug.Log("GameController: Menjalankan Event Tambahan (Cutscene/Sound)...");
            benda.onClickEvent.Invoke();
        }
        // =================================================================


        Debug.Log("Interaksi dengan: " + benda.name);

        // --- LOGIKA ZOOM & BACK ---
        if (benda.tipe == Interactable.Tipe.Zoom || benda.tipe == Interactable.Tipe.Back)
        {
            if (benda.transform.parent != null) 
                benda.transform.parent.gameObject.SetActive(false); // Matikan View Lama
            
            if (benda.targetView != null) 
                benda.targetView.SetActive(true); // Nyalakan View Baru
        }
        
        // --- LOGIKA BUKA WADAH (LEMARI / PUZZLE FOTO) ---
        else if (benda.tipe == Interactable.Tipe.Open)
        {
            // 1. Cek Syarat Item (Array)
            if (benda.requiredItems != null && benda.requiredItems.Length > 0)
            {
                foreach (Sprite butuhIni in benda.requiredItems)
                {
                    // Cek ke Inventory Manager
                    if (InventoryManager.Instance != null)
                    {
                        if (!InventoryManager.Instance.CheckItem(butuhIni))
                        {
                            Debug.Log("Item belum lengkap! Tidak bisa dibuka.");
                            return; // STOP DISINI, JANGAN DIBUKA
                        }
                    }
                }
            }

            // 2. Kalau Lolos Cek (atau gak butuh item), Lakukan Aksi:
            if (benda.openSprite != null)
                benda.GetComponent<SpriteRenderer>().sprite = benda.openSprite;
            
            if (benda.itemInside != null) 
                benda.itemInside.SetActive(true);
            
            benda.GetComponent<BoxCollider2D>().enabled = false;
        }

        // --- LOGIKA AMBIL BARANG (PICKUP) ---
        else if (benda.tipe == Interactable.Tipe.Pickup)
        {
            // 1. Masukkan ke Inventory DULU
            if (InventoryManager.Instance != null)
            {
                Sprite iconBarang = benda.GetComponent<SpriteRenderer>().sprite;
                InventoryManager.Instance.AddItem(iconBarang);
            }

            // --- LOGIKA MUNCULKAN OBJEK LAIN (TOMBOL BACK) ---
            if (benda.activateOnPickup != null)
            {
                benda.activateOnPickup.SetActive(true);
                Debug.Log("Memicu objek: " + benda.activateOnPickup.name);
            }

            // 2. Matikan benda ini (Kunci hilang dari dunia)
            benda.gameObject.SetActive(false);
            Debug.Log("ITEM DIAMBIL & MASUK TAS!");
        }
    }
}