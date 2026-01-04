using UnityEngine;
using UnityEngine.EventSystems; // Wajib ada

public class CursorTrigger : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    // Script ini UNIVERSAL. Bisa dipasang di Kepingan Foto, Lemari, Pintu, Kunci, dll.
    
    public void OnPointerEnter(PointerEventData eventData)
    {
        // Panggil Manager untuk ubah jadi Tangan
        if (CursorManager.Instance != null)
        {
            CursorManager.Instance.SetHandCursor();
        }
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        // Panggil Manager untuk ubah jadi Panah Biasa
        if (CursorManager.Instance != null)
        {
            CursorManager.Instance.SetNormalCursor();
        }
    }
}