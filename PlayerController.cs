using System.Collections;         
using UnityEngine;
using UnityEngine.UI;

public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 5f;

    [Header("Shooting")]
    public GameObject bulletPrefab;
    public Transform firePoint;
    public float fireRate = 0.4f; 
    private float nextFireTime = 0f;

    [Header("Health")]
    public int maxHealth = 100;
    public int currentHealth;
    public Slider healthBar;

    [Header("Speed Boost")]
    public float defaultSpeed = 5f; 
    private bool isSpeedBoosted = false;

    void Start()
    {
        defaultSpeed = moveSpeed;

        currentHealth = maxHealth;
        if (healthBar != null)
        {
            healthBar.maxValue = maxHealth;
            healthBar.value = currentHealth;
        }
    }

    void Update()
    {
        float h = Input.GetAxis("Horizontal");
        float v = Input.GetAxis("Vertical");
        transform.Translate(new Vector3(h, v, 0) * moveSpeed * Time.deltaTime);

        if (Input.GetKey(KeyCode.Space) && Time.time >= nextFireTime)
        {
            Shoot();
        }
    }

    void Shoot()
    {
        nextFireTime = Time.time + fireRate; 
        Instantiate(bulletPrefab, firePoint.position, firePoint.rotation);
    }

    public void TakeDamage(int damage)
    {
        currentHealth -= damage;
        Debug.Log("Player took damage! Current health: " + currentHealth);

        if (healthBar != null)
        {
            healthBar.value = currentHealth;
        }

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    void Die()
    {
        Debug.Log("Player Died!");
        UnityEngine.SceneManagement.SceneManager.LoadScene(
            UnityEngine.SceneManagement.SceneManager.GetActiveScene().name
        );
    }

    public void ApplyFireRateBoost(float multiplier, float duration)
    {
        StartCoroutine(FireRateBoostRoutine(multiplier, duration));
    }

    private IEnumerator FireRateBoostRoutine(float multiplier, float duration)
    {
        float originalFireRate = fireRate;
        fireRate *= multiplier; 
        Debug.Log("Fire rate boosted! New fireRate = " + fireRate);

        yield return new WaitForSeconds(duration);

        fireRate = originalFireRate;
        Debug.Log("Fire rate reset. fireRate = " + fireRate);
    }

    public void ApplySpeedBoost(float multiplier, float duration)
    {
        StartCoroutine(SpeedBoostRoutine(multiplier, duration));
    }

    private IEnumerator SpeedBoostRoutine(float multiplier, float duration)
    {
        if (isSpeedBoosted)
            yield break;  

        isSpeedBoosted = true;

        float originalSpeed = moveSpeed;
        moveSpeed = originalSpeed * multiplier;
        Debug.Log("Speed boost! New moveSpeed = " + moveSpeed);

        yield return new WaitForSeconds(duration);

        moveSpeed = originalSpeed;
        isSpeedBoosted = false;
        Debug.Log("Speed boost ended. moveSpeed = " + moveSpeed);
    }
}
