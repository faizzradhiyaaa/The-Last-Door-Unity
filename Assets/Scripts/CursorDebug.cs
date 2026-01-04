using UnityEngine;

public class MouseDebug : MonoBehaviour
{
    void Update()
    {
        // Setiap kali klik kiri mouse
        if (Input.GetMouseButtonDown(0))
        {
            Vector2 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            RaycastHit2D hit = Physics2D.Raycast(mousePos, Vector2.zero);

            if (hit.collider != null)
            {
                Debug.Log("MOUSE MENDARAT DI: " + hit.collider.gameObject.name);
            }
            else
            {
                Debug.Log("MOUSE MENDARAT DI: ANGIN (Tidak ada Collider)");
            }
        }
    }
}