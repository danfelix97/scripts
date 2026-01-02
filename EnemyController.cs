using UnityEngine;
public class EnemyController : MonoBehaviour
{
    public Transform player;
    public float speed = 2f;
    void Update()
    {
        if (player != null)
        {
            Vector3 dir = (player.position - transform.position).normalized;
            transform.Translate(dir * speed * Time.deltaTime, Space.World);
        }
    }
}