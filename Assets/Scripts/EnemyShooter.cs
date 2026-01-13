using UnityEngine;

public class EnemyShooter : MonoBehaviour
{
    public GameObject projectilePrefab;
    public Transform playerHead;
    public float shootInterval = 3f;

    private float timer = 0f;

    void Start()
    {
        // Si no has arrastrado la cámara en el inspector, la busca por Tag
        if (playerHead == null && Camera.main != null)
        {
            playerHead = Camera.main.transform;
        }
    }

    void Update()
    {
        timer += Time.deltaTime;

        if (timer >= shootInterval)
        {
            Shoot();
            timer = 0f;
        }
    }

    void Shoot()
    {
        if (projectilePrefab == null) return;

        // 'transform.position' es la posición actual del fantasma.
        // Si el fantasma se mueve, esta posición CAMBIA.
        GameObject p = Instantiate(projectilePrefab, transform.position, Quaternion.identity);

        SlowProjectile sp = p.GetComponent<SlowProjectile>();

        if (sp != null)
        {
            sp.target = playerHead;
        }
        else
        {
            Debug.LogError("La bola instanciada no tiene el script SlowProjectile!");
        }
    }
}