using UnityEngine;

public class PursuerV2 : MonoBehaviour
{
    public Transform target;
    public Target targetScript; // This will be assigned to the real target script
    [Header("Speed")]
    [Range(0f, 10f)]
    public float speed = 0.249f;

    void Update()
    {
        if (target != null && targetScript != null)
        {
            Vector3 targetPosition = target.position;

            // pull manual velocity from the target
            Vector3 targetVelocity = targetScript.manualVelocity;

            float distance = Vector3.Distance(transform.position, targetPosition);
            float timeToReach = distance / speed;
            Vector3 predictedTargetPos = targetPosition + targetVelocity * timeToReach;

            Vector3 direction = (predictedTargetPos - transform.position).normalized;
            transform.position += direction * speed * Time.deltaTime;

            if (direction != Vector3.zero)
            {
                float angleDeg = Mathf.Atan2(direction.x, direction.z) * Mathf.Rad2Deg;
                transform.rotation = Quaternion.Euler(0, angleDeg, 0);
            }
        }
    }
}
