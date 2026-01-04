using UnityEngine;
using UnityEngine.EventSystems;

public class KeyPickupTrigger : MonoBehaviour, IPointerClickHandler
{
    [Header("1. Inventory")]
    public Sprite itemIcon; 

    [Header("2. Audio Kaget (Saat Klik)")]
    public AudioClip pickupSfx;    // Suara "Kling"
    public AudioClip jumpscareSfx; // Suara "Jreng/Mata"
    
    [Header("3. Tombol Back (Navigasi Brankas)")]
    public GameObject backButtonNav; // Tombol Back Hijau (ke View Full)

    [Header("4. Manager Cutscene")]
    public StorySequence storyManager; // Tarik _OutroManager ke sini

    public void OnPointerClick(PointerEventData eventData)
    {
        // A. Masukkan ke Inventory
        if (InventoryManager.Instance != null && itemIcon != null)
        {
            InventoryManager.Instance.AddItem(itemIcon);
        }

        // B. Mainkan Audio
        if (pickupSfx != null) AudioSource.PlayClipAtPoint(pickupSfx, transform.position);
        if (jumpscareSfx != null) AudioSource.PlayClipAtPoint(jumpscareSfx, transform.position);

        // C. MUNCULKAN TOMBOL BACK (Supaya nanti bisa keluar dari Brankas)
        if (backButtonNav != null) 
        {
            backButtonNav.SetActive(true);
        }

        // D. MULAI CUTSCENE (Langsung Overlay di layar)
        if (storyManager != null)
        {
            storyManager.StartCutscene();
        }

        // E. Hilangkan Kunci (Mata di belakang otomatis terlihat)
        gameObject.SetActive(false);
    }
}