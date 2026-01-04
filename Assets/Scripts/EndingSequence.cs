using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;
using UnityEngine.SceneManagement;

public class EndingSequence : MonoBehaviour
{
    [Header("UI Components")]
    public Image whiteFadePanel; 
    public TextMeshProUGUI epilogueText; 
    public Camera mainCamera;       

    [Header("Audio Components")]
    public AudioSource audioSource; // Komponen speaker
    public AudioClip doorSfx;       // Suara Pintu
    public AudioClip tinnitusSfx;   // Suara Nginggg (Saat Layar Putih)
    public AudioClip droneBgm;      // Suara Drone/Sedih (Saat Teks)

    [Header("Camera Zoom")]
    public float targetZoom = 2.5f; 
    public float startDelay = 2.0f; 

    [Header("Text Settings")]
    [TextArea(2, 3)]
    public string[] sentences; 
    public float textFadeInDuration = 1.5f; 
    public float textStayDuration = 3.0f;   
    public float textFadeOutDuration = 1.0f; 
    
    [Header("Scene")]
    public string mainMenuSceneName = "MainMenu"; 

    private bool isEndingStarted = false;

    public void StartEnding()
    {
        if (isEndingStarted) return;
        isEndingStarted = true;
        StartCoroutine(PlayEndingAnimation());
    }

    IEnumerator PlayEndingAnimation()
    {
        // --- PHASE 1: PINTU TERBUKA ---
        Debug.Log("Audio: Pintu");
        if(audioSource != null && doorSfx != null) audioSource.PlayOneShot(doorSfx);

        // Zoom Kamera
        float timer = 0;
        float initialSize = mainCamera.orthographicSize;
        while (timer < startDelay)
        {
            if (mainCamera != null)
                mainCamera.orthographicSize = Mathf.Lerp(initialSize, targetZoom, timer / startDelay);
            timer += Time.deltaTime;
            yield return null;
        }

        // --- PHASE 2: LAYAR MEMUTIH (TINNITUS) ---
        Debug.Log("Audio: Tinnitus");
        if (audioSource != null && tinnitusSfx != null)
        {
            audioSource.clip = tinnitusSfx;
            audioSource.loop = true; // Biar bunyi terus
            audioSource.Play();
        }

        // Fade Putih
        if(whiteFadePanel != null)
        {
            whiteFadePanel.gameObject.SetActive(true);
            yield return StartCoroutine(FadeCanvasGroup(whiteFadePanel.GetComponent<CanvasGroup>(), 0f, 1f, 2.0f));
        }

        // --- PHASE 3: TEKS MUNCUL (DRONE SEDIH) ---
        Debug.Log("Audio: Drone Sedih");
        if (audioSource != null && droneBgm != null)
        {
            audioSource.Stop(); // Matikan Tinnitus
            audioSource.clip = droneBgm;
            audioSource.loop = true;
            audioSource.Play(); // Mainkan Drone
        }

        // Looping Kalimat
        if(epilogueText != null)
        {
            epilogueText.gameObject.SetActive(true);
            foreach (string sentence in sentences)
            {
                epilogueText.text = sentence;
                yield return StartCoroutine(FadeText(epilogueText, 0f, 1f, textFadeInDuration));
                yield return new WaitForSeconds(textStayDuration);
                yield return StartCoroutine(FadeText(epilogueText, 1f, 0f, textFadeOutDuration));
            }
        }

        // Selesai -> Main Menu
        yield return new WaitForSeconds(1.0f);
        SceneManager.LoadScene(mainMenuSceneName);
    }

    // -- FUNGSI BANTUAN --
    IEnumerator FadeCanvasGroup(CanvasGroup cg, float startAlpha, float endAlpha, float duration)
    {
        float startTime = Time.time;
        while (Time.time < startTime + duration)
        {
            float t = (Time.time - startTime) / duration;
            cg.alpha = Mathf.Lerp(startAlpha, endAlpha, t);
            yield return null;
        }
        cg.alpha = endAlpha;
    }

    IEnumerator FadeText(TextMeshProUGUI txt, float startAlpha, float endAlpha, float duration)
    {
        float startTime = Time.time;
        Color color = txt.color;
        while (Time.time < startTime + duration)
        {
            float t = (Time.time - startTime) / duration;
            color.a = Mathf.Lerp(startAlpha, endAlpha, t);
            txt.color = color;
            yield return null;
        }
        color.a = endAlpha;
        txt.color = color;
    }
}