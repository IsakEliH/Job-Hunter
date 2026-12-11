using UnityEngine;

public class EnemyCatch : MonoBehaviour
{
    private void OnTriggerStay2D(Collider2D other)
    {
        if (!other.CompareTag("Player"))
        {
            return;
        }

        CaughtManager.Instance.PlayerCaught();
    }
}
