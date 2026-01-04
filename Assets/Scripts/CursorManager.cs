using UnityEngine;

public class CursorManager : MonoBehaviour
{
    public static CursorManager Instance;

    [Header("Normal Cursor Settings")]
    public Texture2D normalCursor;
    // Biasanya (0,0) untuk panah standar
    public Vector2 normalHotspot = Vector2.zero; 

    [Header("Hand/Interact Cursor Settings")]
    public Texture2D handCursor;
    // Sesuaikan ini dengan ujung jari pada gambar kursor tangan Anda
    public Vector2 handHotspot = new Vector2(16, 16); 

    void Awake()
    {
        // Singleton Pattern
        if (Instance == null)
        {
            Instance = this;
            // Jika Anda ingin CursorManager ini bertahan saat pindah scene,
            // Hapus tanda komentar (//) pada baris di bawah ini:
            // DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Start()
    {
        SetNormalCursor();
    }

    /// <summary>
    /// Mengubah kursor menjadi tampilan default (Normal).
    /// </summary>
    public void SetNormalCursor()
    {
        if (normalCursor != null)
        {
            Cursor.SetCursor(normalCursor, normalHotspot, CursorMode.Auto);
        }
        else
        {
            // Jika texture null, kembali ke kursor sistem default
            Cursor.SetCursor(null, Vector2.zero, CursorMode.Auto);
        }
    }

    /// <summary>
    /// Mengubah kursor menjadi tampilan interaksi (Tangan).
    /// </summary>
    public void SetHandCursor()
    {
        if (handCursor != null)
        {
            Cursor.SetCursor(handCursor, handHotspot, CursorMode.Auto);
        }
    }
}