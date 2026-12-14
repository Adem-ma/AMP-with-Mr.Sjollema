using UnityEngine;

public class drag : MonoBehaviour
{
    private Vector3 offset;


    private Vector3 GetMouseWorldPosition()
    {
        Vector3 mousePoint = Input.mousePosition;

        mousePoint.z = Camera.main.ScreenToWorldPoint(transform.position).z;

        return Camera.main.ScreenToWorldPoint(mousePoint);
    }

    private void OnMouseDown()
    {
        offset = transform.position - GetMouseWorldPosition();
    }

    private void OnMouseDrag()
    {
      transform.position = GetMouseWorldPosition() + offset;
    }


}
