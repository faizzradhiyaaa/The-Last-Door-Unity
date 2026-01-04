using UnityEngine;
using UnityEngine.UI;

public class InventoryManager : MonoBehaviour
{
    public static InventoryManager Instance;

    [Header("Tarik Slot_0 sampai Slot_5 ke sini")]
    public Image[] slots; // Array untuk Slot UI

    void Awake()
    {
        Instance = this;
    }

    // Fungsi Nambah Item
    public void AddItem(Sprite itemIcon)
    {
        for (int i = 0; i < slots.Length; i++)
        {
            if (slots[i].sprite == null || slots[i].color.a == 0)
            {
                slots[i].sprite = itemIcon;
                slots[i].color = Color.white;
                return;
            }
        }
        Debug.Log("Inventory Penuh!");
    }

    // Fungsi Cek Item (Untuk Puzzle)
    public bool CheckItem(Sprite requiredItem)
    {
        for (int i = 0; i < slots.Length; i++)
        {
            // Cek apakah slot ini punya gambar yang sama dengan yang dicari
            if (slots[i].sprite == requiredItem)
            {
                return true; // Ada!
            }
        }
        return false; // Gak punya
    }

    // --- FUNGSI INI YANG TADI HILANG (PENYEBAB ERROR) ---
    public void RemoveItem(Sprite itemToRemove)
    {
        for (int i = 0; i < slots.Length; i++)
        {
            if (slots[i].sprite == itemToRemove)
            {
                slots[i].sprite = null;       // Hapus gambarnya
                
                // Ubah warna jadi transparan
                Color tempColor = slots[i].color;
                tempColor.a = 0; 
                slots[i].color = tempColor;

                Debug.Log("Item berhasil dihapus dari inventory.");
                return;
            }
        }
    }
}