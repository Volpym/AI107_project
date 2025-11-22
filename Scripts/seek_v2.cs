using UnityEngine;

public class SeekerV2 : MonoBehaviour
{
    public Transform target;
    [Header("Speed")]
    [Range(0f, 10f)]
    public float speed = 0.249f;
    

    void Update()
    {
        if (target != null)
        {
            Vector3 direction = (target.position - transform.position).normalized;
            transform.position += direction * speed * Time.deltaTime;

            if (direction != Vector3.zero)
            {
                float angleDeg = Mathf.Atan2(direction.x, direction.z) * Mathf.Rad2Deg;
                transform.rotation = Quaternion.Euler(0, angleDeg, 0);
            }
        }
    }
}
