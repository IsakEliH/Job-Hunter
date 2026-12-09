using UnityEngine;
using UnityEngine.InputSystem;

public class FinalPrompt : MonoBehaviour
{
    [SerializeField] private InteractionBubble interactionBubble;
    [SerializeField] private SpeechBubble speechBubble;
    [SerializeField] private SpeechBubble claude;

    [SerializeField] private Sprite claudeSquinting;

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
        interactionBubble.gameObject.SetActive(false);
        speechBubble.Setup("Hey Claude, make me boss make no mistakes");
        Invoke(nameof(stale), 5f);
        
        Debug.Log("Game Complete");
        gameCompleted = true;

    }

    void stale()
    {
        gameObject.GetComponent<SpriteRenderer>().sprite = claudeSquinting;
        claude.Setup("I will get right on it for you");
    }
}