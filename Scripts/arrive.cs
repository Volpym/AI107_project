using UnityEngine;

public class ArriveBehavior : MonoBehaviour
{
    public float stopRadius = 250f;
    public float decelerationRadius = 500f;
    public Transform target;
    

    [Header("Speed")]
    [Range(0f, 50000f)]
    public float maxSpeed = 10f;

    void Update()
    {
        if (target == null)
            return;

        MeshRenderer renderer = target.GetComponent<MeshRenderer>();
        float radius = 0f;
        if (renderer != null)
            radius = renderer.bounds.extents.x;

        float distance = Vector3.Distance(transform.position, target.position) - radius;

        float currentSpeed = maxSpeed;
        if (distance <= stopRadius)
        {
            currentSpeed = 0f; 
        }
        else if (distance <= decelerationRadius)
        {
            // Decelerate
            currentSpeed = maxSpeed * (distance / decelerationRadius);
        }

        // seek target and rotate to it 
        Vector3 direction = (target.position - transform.position).normalized;
        transform.position += direction * currentSpeed * Time.deltaTime;
        if (direction != Vector3.zero)
        {
            float angleDeg = Mathf.Atan2(direction.x, direction.z) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.Euler(0, angleDeg, 0);
        }
    }
}
