using UnityEngine;

public class Bullet : MonoBehaviour
{
    public float speed = 10f;
    public float lifetime = 3f;

    void Start() => Destroy(gameObject, lifetime);

    void Update() => transform.Translate(Vector3.up * speed * Time.deltaTime);

    private void OnTriggerEnter2D(Collider2D other)
    {
        var enemy = other.GetComponent<Enemy>();
        if (enemy != null)
        {
            enemy.Die();  
            Destroy(gameObject);
        }
    }
}
