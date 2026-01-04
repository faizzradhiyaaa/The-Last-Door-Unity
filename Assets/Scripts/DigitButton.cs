using UnityEngine;
using TMPro; 
using UnityEngine.EventSystems;

public class DigitButton : MonoBehaviour, IPointerClickHandler
{
    public int currentNumber = 0;
    public BrankasPuzzle manager; 
    private TextMeshPro textMesh; 

    void Start()
    {
        textMesh = GetComponent<TextMeshPro>();
        UpdateVisual();
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        currentNumber++;
        if (currentNumber > 9) currentNumber = 0; // Reset ke 0 setelah 9
        UpdateVisual();
        manager.CheckCode(); // Lapor ke manager
    }

    void UpdateVisual()
    {
        if(textMesh != null) textMesh.text = currentNumber.ToString();
    }
}