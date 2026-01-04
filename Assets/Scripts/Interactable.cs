using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;
using System.Collections; // Butuh ini untuk Coroutine

public class Interactable : MonoBehaviour, IPointerClickHandler
{
    public enum Tipe { Zoom, Open, Pickup, Back }

    [Header("Jenis Interaksi")]
    public Tipe tipe;

    [Header("1. Data Zoom/Back")]
    public GameObject targetView;
    public GameObject currentView;

    [Header("2. Data Lain")]
    public Sprite openSprite;
    public GameObject itemInside;
    public GameObject activateOnPickup;
    public Sprite[] requiredItems;

    [Header("3. Event Tambahan")]
    public UnityEvent onClickEvent;

    public void OnPointerClick(PointerEventData eventData)
    {
        // 1. Jalankan Event (Cutscene) DULUAN
        if (onClickEvent != null)
        {
            Debug.Log("MENGIRIM SINYAL CUTSCENE..."); // Cek log ini nanti
            onClickEvent.Invoke();
        }

        // 2. Tunda kematian/pindah ruangan sebentar (0.1 detik)
        StartCoroutine(DelayedAction());
    }

    IEnumerator DelayedAction()
    {
        // Tunggu sekejap agar sinyal Event sempat sampai
        yield return new WaitForSeconds(0.1f);

        // BARU LAKUKAN LOGIKA PINDAH
        if (tipe == Tipe.Zoom)
        {
            if (currentView != null) currentView.SetActive(false);
            else transform.parent.gameObject.SetActive(false);
            
            if (targetView != null) targetView.SetActive(true);
        }
        else if (tipe == Tipe.Back)
        {
            if (currentView != null) currentView.SetActive(false);
            else transform.parent.gameObject.SetActive(false);

            if (targetView != null) targetView.SetActive(true);
        }
        else if (tipe == Tipe.Pickup)
        {
            if(activateOnPickup != null) activateOnPickup.SetActive(true);
            gameObject.SetActive(false);
        }
    }
}