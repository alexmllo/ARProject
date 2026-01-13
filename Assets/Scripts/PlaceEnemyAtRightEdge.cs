using UnityEngine;

public class PlaceEnemyAtRightEdge : MonoBehaviour
{
    public string effectMeshName = "EffectMesh";
    public float heightOffset = 0.0f; 

    void Start()
    {
        GameObject effect = GameObject.Find(effectMeshName);
        if (effect == null)
        {
            Debug.LogWarning("No s'ha trobat l'objecte EffectMesh");
            return;
        }

        MeshFilter mf = effect.GetComponent<MeshFilter>();
        if (mf == null || mf.sharedMesh == null)
        {
            Debug.LogWarning("EffectMesh no té MeshFilter o no té malla");
            return;
        }

        Bounds b = mf.sharedMesh.bounds;

        Vector3 rightLocal = new Vector3(b.max.x, b.center.y, b.center.z);

        Vector3 rightWorld = effect.transform.TransformPoint(rightLocal);

        rightWorld.y += heightOffset;

        transform.position = rightWorld;

        Vector3 centerWorld = effect.transform.TransformPoint(b.center);
        transform.LookAt(new Vector3(centerWorld.x, transform.position.y, centerWorld.z));

        enabled = false;
    }
}
