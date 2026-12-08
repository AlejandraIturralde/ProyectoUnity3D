using UnityEngine;

public class FollowPlayer : MonoBehaviour
{
    public GameObject player;
    public Vector3 offset = new Vector3(0f, 5f, -8f);

    private void LateUpdate()
    {
        if (player == null)
        {
            return;
        }

        // Mantiene la camara detras del vehiculo incluso cuando gira.
        transform.position = player.transform.position + player.transform.rotation * offset;
        transform.LookAt(player.transform.position + Vector3.up * 1.5f);
    }
}
