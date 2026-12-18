using UnityEngine;
using UnityEngine.InputSystem;

public class playerBullets : MonoBehaviour
{
    [SerializeField] private GameObject bulletPrefab;
    [SerializeField] private float bulletSpeed = 10f;
    [SerializeField] private float bulletLifetime = 3f;
    [SerializeField] private float spawnOffset = 0.75f;

    private void Update()
    {
        Keyboard keyboard = Keyboard.current;
        if (keyboard == null || !keyboard.spaceKey.wasPressedThisFrame)
        {
            return;
        }

        if (bulletPrefab == null)
        {
            Debug.LogError("Assign a bullet prefab before firing.", this);
            return;
        }

        GameObject bullet = Instantiate(
            bulletPrefab,
            transform.position + Vector3.up * spawnOffset,
            Quaternion.identity);

        Rigidbody2D rigidbody = bullet.GetComponent<Rigidbody2D>();
        if (rigidbody == null)
        {
            rigidbody = bullet.AddComponent<Rigidbody2D>();
        }

        rigidbody.gravityScale = 0f;
        rigidbody.linearVelocity = Vector2.up * bulletSpeed;
        Destroy(bullet, bulletLifetime);
    }
}