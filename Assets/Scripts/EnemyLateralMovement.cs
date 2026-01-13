using UnityEngine;
using System.Collections;

public class EnemyLateralMovement : MonoBehaviour
{
    public float amplitude = 1.5f;
    public float speed = 1f;
    private Vector3 startPos;

    IEnumerator Start()
    {
        yield return null;

        startPos = transform.position;
    }

    void Update()
    {
        float offset = Mathf.Sin(Time.time * speed) * amplitude;
        transform.position = startPos + transform.right * offset;
    }
}
