using UnityEngine;

public class WeaponPickup : MonoBehaviour
{
    [Header("Fire Rate Pickup")]
    public float duration = 5f;        
    public float fireRateMultiplier = 0.5f; 

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        PlayerController player = other.GetComponent<PlayerController>();
        if (player == null) return;

        player.ApplyFireRateBoost(fireRateMultiplier, duration);

        Destroy(gameObject);
    }
}
