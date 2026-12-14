using UnityEngine;

public class ClickTracker : MonoBehaviour
{
    private Vector3 mousePosition;
    private RaycastHit2D raycastHit2D;
    private Transform clickObject;
    void Update()
    {
        mousePosition = Input.mousePosition;
        Ray mouseRay = Camera.main.ScreenPointToRay( mousePosition );
        if (Input.GetMouseButtonDown(0))
        {
            raycastHit2D = Physics2D.Raycast(mouseRay.origin, mouseRay.direction);
            clickObject = raycastHit2D ? raycastHit2D.collider.transform : null;
            if (clickObject)
            {
                if (clickObject.GetComponent<SpriteRenderer>().color == Color.white)
                {
                    clickObject.GetComponent<SpriteRenderer>().color = Color.gray;
                }
                else if (clickObject.GetComponent<SpriteRenderer>().color == Color.gray)
                {
                    clickObject.GetComponent<SpriteRenderer>().color = Color.white;
                }
            }
        }
    }
}
