using UnityEngine;

[ExecuteInEditMode] // Agar efeknya langsung terlihat tanpa Play
public class SetSortingLayer : MonoBehaviour
{
    public string sortingLayerName = "Default";
    public int orderInLayer = 20; // Angka tinggi biar pasti di depan

    private Renderer myRenderer;

    void Start()
    {
        UpdateLayer();
    }

    void Update()
    {
        // Update terus biar kalau diubah di editor langsung berubah
        UpdateLayer();
    }

    void UpdateLayer()
    {
        if (myRenderer == null) myRenderer = GetComponent<Renderer>();

        if (myRenderer != null)
        {
            myRenderer.sortingLayerName = sortingLayerName;
            myRenderer.sortingOrder = orderInLayer;
        }
    }
}