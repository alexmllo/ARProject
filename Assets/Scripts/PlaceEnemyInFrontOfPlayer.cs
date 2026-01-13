using UnityEngine;

public class PlaceEnemyInFrontOfPlayer : MonoBehaviour
{
    public Transform playerHead;
    public float distance = 4f;

    void Awake()
    {
        if (playerHead == null)
        {
            Debug.LogWarning("No s'ha assignat la càmera del jugador a PlaceEnemyInFrontOfPlayer.");
            return;
        }

        transform.position = playerHead.position + playerHead.forward * distance;
        transform.LookAt(playerHead);
    }
}