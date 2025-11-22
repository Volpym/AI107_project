    using UnityEngine;

    public class WanderBehavior : MonoBehaviour
    {
        public float circleRadius = 5f;
        
        public float circleDistance = 10f;
        
        public float angleChange = 15f;
        
        public float maxSpeed = 5f;
        
        public float maxForce = 2f;
        
        
        // Private variables
        private Vector3 velocity;
        private float wanderAngle = 0f;
        private Vector3 wanderTarget;

        void Start()
        {
            velocity = transform.forward * maxSpeed;
            wanderAngle = Random.Range(0f, 360f);
        }

        void Update()
        {
            Vector3 steeringForce = Wander();
            steeringForce = Vector3.ClampMagnitude(steeringForce, maxForce);
            
            velocity += steeringForce * Time.deltaTime;
            velocity = Vector3.ClampMagnitude(velocity, maxSpeed);
            
            transform.position += velocity * Time.deltaTime;
            
            if (velocity.magnitude > 0.01f)
            {
                transform.forward = velocity.normalized;
            }
        }

        Vector3 Wander()
        {
            Vector3 circleCenter = transform.position + velocity.normalized * circleDistance;
            float angleChangeRad = angleChange * Mathf.Deg2Rad;
            wanderAngle += Random.Range(-angleChangeRad, angleChangeRad);
            Vector3 displacement = new Vector3(
                circleRadius * Mathf.Cos(wanderAngle),
                0f,
                circleRadius * Mathf.Sin(wanderAngle)
            );
            displacement = transform.TransformDirection(displacement);
            wanderTarget = circleCenter + displacement;
            return Seek(wanderTarget);
        }

        Vector3 Seek(Vector3 target)
        {
            Vector3 desired = (target - transform.position).normalized * maxSpeed;
            
            Vector3 steer = desired - velocity;
            
            return steer;
        }

    }
