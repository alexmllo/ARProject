using Meta.XR.MRUtilityKit;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [Header("Referencias")]
    public GameObject ghostPrefab; // Arrastra aquí el FANTASMA desde tu carpeta de PROYECTO
    private GameObject spawnedGhost; // Aquí guardaremos el fantasma que se cree en las gafas

    public float spawnTimer = 3f;
    public float heightMin = 1.0f;
    public float heightMax = 1.8f;

    private float timer;

    void Update()
    {
        if (MRUK.Instance == null || !MRUK.Instance.IsInitialized)
            return;

        // 1. Si el fantasma no existe todavía, lo creamos una sola vez
        if (spawnedGhost == null && ghostPrefab != null)
        {
            spawnedGhost = Instantiate(ghostPrefab, transform.position, Quaternion.identity);
            // Hacemos que el fantasma sea HIJO de este objeto para que se muevan juntos
            spawnedGhost.transform.SetParent(this.transform);
        }

        // 2. Lógica de temporizador para mover el objeto vacío (y con él, al fantasma hijo)
        timer += Time.deltaTime;
        if (timer >= spawnTimer)
        {
            TeleportEnemy();
            timer = 0;
        }
    }

    void TeleportEnemy()
    {
        MRUKRoom room = MRUK.Instance.GetCurrentRoom();
        if (room == null) return;

        Vector3? pos = room.GenerateRandomPositionInRoom(0.3f, false);

        if (pos.HasValue)
        {
            Vector3 finalPos = pos.Value;
            finalPos.y = Random.Range(heightMin, heightMax);

            // Movemos este objeto (el padre). Al ser hijo, el fantasma se moverá automáticamente.
            transform.position = finalPos;

            // Mirar al jugador
            if (Camera.main != null)
            {
                Vector3 lookTarget = Camera.main.transform.position;
                lookTarget.y = transform.position.y;
                transform.LookAt(lookTarget);
            }
        }
    }
}