using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuController : MonoBehaviour
{
    // Pasang fungsi ini di OnClick tombol START
    public void StartGame()
    {
        // Pastikan nama scene Room 1 Anda benar
        SceneManager.LoadScene("Room1_LivingRoom"); 
    }

    // Pasang fungsi ini di OnClick tombol EXIT
    public void QuitGame()
    {
        Debug.Log("Keluar Game");
        Application.Quit();
    }
}