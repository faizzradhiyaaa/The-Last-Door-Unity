using UnityEngine;
using System.Collections;

public class PuzzleManager : MonoBehaviour
{
    [Header("Visual Kepingan (Yang ada di Frame)")]
    public GameObject[] piecesVisuals; // Masukkan 4 objek visual (Slot_Frame) ke sini

    [Header("Hasil Akhir")]
    public GameObject bloodyPhoto; // Foto Keluarga Merah (Family_Blood)

    [Header("Setting Horor")]
    public float shakeDuration = 0.5f; // Lama getaran
    public float shakeMagnitude = 0.2f; // Kekuatan getaran

    // Fungsi ini dipanggil setiap kali ada 1 keping terpasang
    public void CheckProgress()
    {
        int activeCount = 0;

        // Cek berapa keping yang sudah nyala (aktif)
        foreach (GameObject piece in piecesVisuals)
        {
            // Kita cek apakah komponen SpriteRenderer-nya sudah nyala/aktif
            if (piece.GetComponent<SpriteRenderer>().enabled == true)
            {
                activeCount++;
            }
        }

        // Jika sudah 4 keping, JALANKAN HOROR!
        if (activeCount >= 4)
        {
            StartCoroutine(DoHorrorEffect());
        }
    }

    IEnumerator DoHorrorEffect()
    {
        // Tunggu sebentar (jeda dramatis)
        yield return new WaitForSeconds(0.2f);

        // 1. Matikan semua kepingan kecil (biar gak numpuk)
        foreach (GameObject piece in piecesVisuals)
        {
             // Matikan gambar spritenya saja
             piece.GetComponent<SpriteRenderer>().enabled = false;
        }

        // 2. Munculkan Foto Merah
        bloodyPhoto.SetActive(true);

        // 3. EFEK GETAR (SHAKE)
        Vector3 originalPos = bloodyPhoto.transform.localPosition;
        float elapsed = 0.0f;

        while (elapsed < shakeDuration)
        {
            float x = Random.Range(-1f, 1f) * shakeMagnitude;
            float y = Random.Range(-1f, 1f) * shakeMagnitude;

            bloodyPhoto.transform.localPosition = new Vector3(originalPos.x + x, originalPos.y + y, originalPos.z);

            elapsed += Time.deltaTime;
            yield return null;
        }

        // Kembalikan posisi semula setelah getar
        bloodyPhoto.transform.localPosition = originalPos;
        
        Debug.Log("Puzzle Selesai - Efek Horor Aktif!");
    }
}