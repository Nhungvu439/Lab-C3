using UnityEngine;

public class SignedAngleRotation : MonoBehaviour
{
    public Camera cam;
    public float currentAngle;

    void Update()
    {
        Vector3 mousePos = Input.mousePosition;
        mousePos.z = cam.transform.position.y;

        Vector3 worldPos = cam.ScreenToWorldPoint(mousePos);
        Vector3 direction = worldPos - transform.position;
        direction.y = 0;

        Vector2 forward2D = new Vector2(transform.forward.x, transform.forward.z);
        Vector2 dir2D = new Vector2(direction.x, direction.z);

        currentAngle = Vector2.SignedAngle(forward2D, dir2D);

        transform.Rotate(0, currentAngle * Time.deltaTime, 0);
    }
}
