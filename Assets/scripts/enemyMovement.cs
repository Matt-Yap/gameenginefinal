using UnityEngine;

public class enemyMovement : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 2f;
    [SerializeField] private float directionInterval = 3f;

    private float direction = 1f;
    private float directionTimer;

    private void Update()
    {
        directionTimer += Time.deltaTime;

        if (directionTimer >= directionInterval)
        {
            direction *= -1f;
            directionTimer -= directionInterval;
        }

        transform.Translate(Vector3.right * direction * moveSpeed * Time.deltaTime, Space.World);
    }
}
