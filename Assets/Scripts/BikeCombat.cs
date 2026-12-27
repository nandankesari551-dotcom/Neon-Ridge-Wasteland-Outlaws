using UnityEngine;

public class BikeCombat : MonoBehaviour
{
    public int health = 100;
    public float shotCooldown = 0.18f;
    public float projectileSpeed = 70f;

    private float cooldown;

    private void Update()
    {
        cooldown -= Time.deltaTime;
        if (Input.GetMouseButton(0) && cooldown <= 0f)
        {
            Shoot();
            cooldown = shotCooldown;
        }
    }

    private void Shoot()
    {
        GameObject projectile = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        projectile.name = "Plasma Bolt";
        projectile.transform.position = transform.position + transform.forward * 2.2f + Vector3.up * 0.8f;
        projectile.transform.localScale = Vector3.one * 0.18f;
        projectile.GetComponent<Renderer>().material.color = new Color(0f, 1f, 1f);

        Rigidbody body = projectile.AddComponent<Rigidbody>();
        body.useGravity = false;
        body.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
        body.velocity = transform.forward * projectileSpeed;
        projectile.AddComponent<Projectile>();
        Object.Destroy(projectile, 3f);
    }

    public void TakeDamage(int amount)
    {
        health -= amount;
        if (health <= 0)
        {
            health = 0;
        }
    }
}

public class Projectile : MonoBehaviour
{
    private void OnCollisionEnter(Collision collision)
    {
        EnemyRaider raider = collision.collider.GetComponentInParent<EnemyRaider>();
        if (raider != null)
        {
            raider.TakeDamage(25);
        }
        Destroy(gameObject);
    }
}
