using UnityEngine;
using UnityEngine.EventSystems; 

public class ItemPickup : MonoBehaviour, IPointerClickHandler
{
    [Header("Settings Inventory")]
    public Sprite itemIcon; 

    [Header("Settings Audio")]
    public AudioClip pickupSfx; // <--- ISI AUDIO KERTAS/PICKUP DISINI
    [Range(0f, 1f)] public float volume = 1.0f; // Pengatur Volume

    public void OnPointerClick(PointerEventData eventData)
    {
        // 1. Masukkan ke Inventory
        if (itemIcon != null && InventoryManager.Instance != null)
        {
            InventoryManager.Instance.AddItem(itemIcon);
            Debug.Log("Mengambil item: " + itemIcon.name);
        }

        // 2. MAINKAN AUDIO (Teknik "PlayClipAtPoint")
        // Ini akan membuat speaker sementara di posisi benda ini.
        // Jadi walaupun benda ini mati (SetActive false), suara tetap lanjut bunyi!
        if (pickupSfx != null)
        {
            AudioSource.PlayClipAtPoint(pickupSfx, transform.position, volume);
        }

        // 3. Reset Kursor
        if (CursorManager.Instance != null) CursorManager.Instance.SetNormalCursor();

        // 4. Hilangkan Benda
        gameObject.SetActive(false); 
    }
}