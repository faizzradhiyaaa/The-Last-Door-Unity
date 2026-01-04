using UnityEngine;
using UnityEngine.UI;
using TMPro; // Wajib ada agar TextMeshPro (TMP) terbaca
using System.Collections;
using UnityEngine.SceneManagement; // Wajib ada untuk pindah scene

public class StorySequence : MonoBehaviour
{
    // --- BAGIAN INI YANG MEMBUAT KOTAK MUNCUL DI INSPECTOR ---
    [Header("Hubungkan UI Disini (Drag & Drop)")]
    public GameObject cutscenePanel;      // Tarik Panel Hitam ke sini
    public TextMeshProUGUI storyText;     // Tarik Objek Text (TMP) ke sini
    public GameObject nextButton;         // Tarik Tombol Panah Kanan ke sini

    [Header("Tulis Cerita & Setting Disini")]
    [TextArea(3, 5)] 
    public string monologue;              // <--- TULIS CERITA ANDA DI SINI (Bisa lewat Inspector atau tulis di bawah)
    public float typingSpeed = 0.05f;     // Kecepatan mengetik
    public string nextSceneName;          // <--- TULIS NAMA SCENE TUJUAN (Contoh: "Room2_LeoRoom")

    // --- LOGIKA PROGRAM (JANGAN DIUBAH KECUALI PAHAM) ---
    
    // Fungsi ini dipanggil oleh Event Trigger di Tombol Hijau
    public void StartCutscene()
    {
        Debug.Log("Cutscene Dimulai!"); // Cek di Console apakah jalan
        
        // 1. Nyalakan Layar Hitam
        if(cutscenePanel != null) 
            cutscenePanel.SetActive(true);
            
        // 2. Matikan dulu tombol Next (biar teks selesai dulu baru muncul)
        if(nextButton != null)
            nextButton.SetActive(false);

        // 3. Mulai animasi ngetik
        StartCoroutine(TypeText());
    }

    // Sistem pengetikan per huruf
    IEnumerator TypeText()
    {
        if(storyText != null)
        {
            storyText.text = ""; // Kosongkan teks lama
            
            // Loop untuk memecah kalimat jadi huruf
            foreach (char letter in monologue.ToCharArray())
            {
                storyText.text += letter; 
                yield return new WaitForSeconds(typingSpeed); 
            }
        }
        
        // Jeda sedikit setelah teks selesai
        yield return new WaitForSeconds(0.5f);

        // 4. Munculkan Tombol Next/Panah Kanan
        if(nextButton != null)
            nextButton.SetActive(true);
    }

    // Fungsi untuk Tombol Next (Pindah Room)
    public void GoToNextRoom()
    {
        // Pindah scene sesuai nama yang Anda tulis
        SceneManager.LoadScene(nextSceneName);
    }
}