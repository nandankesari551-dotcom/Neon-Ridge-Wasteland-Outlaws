using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class EnemyRaider : MonoBehaviour
{
    public int health = 100;
    public float speed = 9f;
    public float damageRange = 8f;
    public float attackCooldown = 1.2f;

    private Transform target;
    private Rigidbody rb;
    private float cooldown;

    public void Initialize(Transform targetTransform)
    {
        target = targetTransform;
    }

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        rb.constraints = RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;
    }

    private void FixedUpdate()
    {
        if (target == null) return;
        Vector3 toTarget = target.position - transform.position;
        toTarget.y = 0f;
        if (toTarget.sqrMagnitude < 0.01f) return;

        Vector3 direction = toTarget.normalized;
        rb.AddForce(direction * speed, ForceMode.Acceleration);
        transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(direction), Time.fixedDeltaTime * 3f);
    }

    private void Update()
    {
        cooldown -= Time.deltaTime;
        if (target == null || cooldown > 0f) return;

        if (Vector3.Distance(transform.position, target.position) <= damageRange)
        {
            BikeCombat bike = target.GetComponent<BikeCombat>();
            if (bike != null)
            {
                bike.TakeDamage(8);
                cooldown = attackCooldown;
            }
        }
    }

    public void TakeDamage(int amount)
    {
        health -= amount;
        if (health <= 0)
        {
            Destroy(gameObject);
        }
    }
}
