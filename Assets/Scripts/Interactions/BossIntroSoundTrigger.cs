using UnityEngine;

public class BossIntroSoundTrigger : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            AudioManager.Instance?.PlayBossIntroSound();
            Destroy(gameObject);
        }
    }
}