using UnityEngine;

public class RangedEnemy : MonoBehaviour
{
    public Transform player;
    public GameObject projectilePrefab;
    public Transform firePoint;
    public float moveSpeed = 1.5f;
    public float shootInterval = 2f;
    public float attackRange = 6f;

    private float nextShootTime;

    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player").transform;
    }

    void Update()
    {
        if (player == null) return;

        float distance = Vector2.Distance(transform.position, player.position);
        if (distance > attackRange)
        {
            transform.position = Vector2.MoveTowards(
                transform.position,
                player.position,
                moveSpeed * Time.deltaTime
            );
        }
        else
        {
            Vector2 dir = (player.position - transform.position).normalized;
            transform.up = dir;

            if (Time.time >= nextShootTime)
            {
                Shoot();
                nextShootTime = Time.time + shootInterval;
            }
        }
    }

    void Shoot()
    {
    if (!projectilePrefab || !firePoint || !player) return;

    Vector2 dir = (player.position - firePoint.position).normalized;
    float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
    firePoint.rotation = Quaternion.Euler(0, 0, angle - 90f); 

    Instantiate(projectilePrefab, firePoint.position, firePoint.rotation);
    }
}
