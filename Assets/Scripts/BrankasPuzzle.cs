using UnityEngine;

public class BrankasPuzzle : MonoBehaviour
{
    public string correctCode = "452"; 
    public DigitButton[] digits; 
    
    public GameObject closedSafe; // Visual_Closed
    public GameObject openSafe;   // Visual_Open

    public void CheckCode()
    {
        string currentCode = "";
        foreach (DigitButton digit in digits)
        {
            currentCode += digit.currentNumber.ToString();
        }

        if (currentCode == correctCode)
        {
            Debug.Log("KODE BENAR!");
            if(closedSafe != null) closedSafe.SetActive(false);
            if(openSafe != null) openSafe.SetActive(true);
            
            // Matikan collider angka biar gak bisa dipencet lagi
            foreach (DigitButton digit in digits) digit.GetComponent<Collider2D>().enabled = false;
        }
    }
}