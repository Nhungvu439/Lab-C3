using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public float speed = 5f;

    void Update()
    {
        float h = Input.GetAxis("Horizontal"); // A D
        float v = Input.GetAxis("Vertical");   // W S

        Vector3 direction = new Vector3(h, 0, v);

        if (direction.magnitude > 1f)
        {
            direction = direction.normalized;
        }

        transform.Translate(direction * speed * Time.deltaTime, Space.World);
    }

    void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawLine(
            transform.position,
            transform.position + transform.forward
        );
    }
}
