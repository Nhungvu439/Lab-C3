using UnityEngine;

public class TurretRotation : MonoBehaviour
{
    public Transform target;
    public float rotateSpeed = 90f;
    public bool smoothRotation = false;

    void Update()
    {
        if (target == null) return;

        Vector3 direction = target.position - transform.position;
        direction.y = 0;

        Quaternion lookRotation = Quaternion.LookRotation(direction);

        if (smoothRotation)
        {
            transform.rotation = Quaternion.RotateTowards(
                transform.rotation,
                lookRotation,
                rotateSpeed * Time.deltaTime
            );
        }
        else
        {
            transform.rotation = lookRotation;
        }
    }
}
