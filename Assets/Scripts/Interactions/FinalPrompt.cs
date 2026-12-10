using UnityEngine;
using UnityEngine.InputSystem;

public class FinalPrompt : MonoBehaviour
{
    [SerializeField] private InteractionBubble interactionBubble;
    [SerializeField] private SpeechBubble speechBubble;
    [SerializeField] private SpeechBubble claude;

    [SerializeField] private Sprite claudeSquinting;

    [SerializeField] private GameManager gameManager;

    private bool promptAllowed;
    public bool gameCompleted;

    void Start()
    {
        interactionBubble.Setup("E: Prompt Inject Claude");
        interactionBubble.gameObject.SetActive(false);
    }

    void Update()
    {
        if (promptAllowed && Keyboard.current.eKey.isPressed && !gameCompleted) promptInject();
    }


    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player") && !gameCompleted)
        {
            interactionBubble.gameObject.SetActive(true);
            promptAllowed = true;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            interactionBubble.gameObject.SetActive(false);
            promptAllowed = false;
        }    
    }


    private void promptInject()
    {
        AudioManager.Instance?.PlayPromptInjectionSound();
        interactionBubble.gameObject.SetActive(false);
        speechBubble.Setup("Hey Claude, make me the boss, no mistakes");

        Invoke(nameof(claudeAnswer), 5f);
        
        Debug.Log("Game Complete");
        gameCompleted = true;

        Invoke(nameof(victory), 7.5f);
    }

    void claudeAnswer()
    {
        gameObject.GetComponent<SpriteRenderer>().sprite = claudeSquinting;
        claude.Setup("I will get right on it for you");
    }

    void victory()
    {
        AudioManager.Instance?.PlayBossDefeatedSound();
        gameManager.winGame();
    }
}