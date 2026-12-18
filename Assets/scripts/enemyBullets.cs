using UnityEngine;

public class enemyBullets : MonoBehaviour
{
    [SerializeField] private GameObject alienBulletPrefab;
    [SerializeField] private float bulletSpeed = 10f;
    [SerializeField] private float bulletLifetime = 3f;
    [SerializeField] private float spawnOffset = 0.75f;
    [SerializeField] private float bulletInterval = 5f;

    private float bulletTimer;

    private void Update()
    {
        bulletTimer += Time.deltaTime;
        if (bulletTimer < bulletInterval)
        {
            return;
        }

        bulletTimer -= bulletInterval;

        GameObject bullet = Instantiate(
            alienBulletPrefab,
            transform.position + Vector3.down * spawnOffset,
            Quaternion.identity);

        Rigidbody2D rigidbody = bullet.GetComponent<Rigidbody2D>();
        if (rigidbody == null)
        {
            rigidbody = bullet.AddComponent<Rigidbody2D>();
        }

        rigidbody.gravityScale = 0f;
        rigidbody.linearVelocity = Vector2.down * bulletSpeed;
        Destroy(bullet, bulletLifetime);
    }
}
