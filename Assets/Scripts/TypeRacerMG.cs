using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using TMPro;

public class TypeRacerMG : MonoBehaviour
{
    [Header("Race")]
    [SerializeField] private TMP_Text phraseText;
    [SerializeField] private Image playerFill;
    [SerializeField] private Image opponentFill;
    [SerializeField] private float opponentCharsPerSecond = 3f;
    [SerializeField]
    private string[] phrases =
    {
        "i read the docs",
        "git push --force main",
        "it works on my machine",
        "no copy paste needed",
        "fix it in production"
    };

    [Header("Result")]
    [SerializeField] private TMP_Text resultText;
    [SerializeField] private float resultTime = 1f;

    private string phrase;
    private int typedCount = 0;
    private float opponentTime;
    private float opponentProgress = 0f;
    private bool racing = false;
    private bool finished = false;
    private float wrongTimer = 0f;

    private void OnEnable()
    {
        if (Keyboard.current != null)
        {
            Keyboard.current.onTextInput += OnTextInput;
        }
    }

    private void OnDisable()
    {
        if (Keyboard.current != null)
        {
            Keyboard.current.onTextInput -= OnTextInput;
        }
    }

    private void Start()
    {
        phrase = phrases[Random.Range(0, phrases.Length)];
        opponentTime = phrase.Length / opponentCharsPerSecond;

        playerFill.fillAmount = 0f;
        opponentFill.fillAmount = 0f;
        resultText.gameObject.SetActive(false);
        UpdatePhraseText(false);

        // The race starts immedietly
        racing = true;
    }

    private void Update()
    {
        if (!racing || finished)
        {
            return;
        }

        // The Vibe Coder types on their own
        opponentProgress += Time.deltaTime / opponentTime;
        opponentFill.fillAmount = opponentProgress;

        // Turn the text back to normal after a wrong key
        if (wrongTimer > 0f)
        {
            wrongTimer -= Time.deltaTime;

            if (wrongTimer <= 0f)
            {
                UpdatePhraseText(false);
            }
        }

        if (opponentProgress >= 1f)
        {
            StartCoroutine(EndBattle(false));
        }
    }

    private void OnTextInput(char character)
    {
        if (!racing || finished || typedCount >= phrase.Length)
        {
            return;
        }

        // Ignore Enter, Backspace and other non-letters
        if (char.IsControl(character))
        {
            return;
        }

        char expected = phrase[typedCount];

        if (char.ToLower(character) == char.ToLower(expected))
        {
            typedCount++;
            playerFill.fillAmount = (float)typedCount / phrase.Length;
            UpdatePhraseText(false);

            if (typedCount >= phrase.Length)
            {
                StartCoroutine(EndBattle(true));
            }
        }
        else
        {
            wrongTimer = 0.15f;
            UpdatePhraseText(true);
        }
    }

    private void UpdatePhraseText(bool wrong)
    {
        string typed = phrase.Substring(0, typedCount);
        string next = "";
        string after = "";

        if (typedCount < phrase.Length)
        {
            next = phrase.Substring(typedCount, 1);
            after = phrase.Substring(typedCount + 1);
        }

        string restColor = wrong ? "#FF5555" : "#FFFFFF";

        // Typed part green, next letter underlined, the rest white (red on a wrong key)
        phraseText.text =
            "<color=#5CFF5C>" + typed + "</color>" +
            "<color=" + restColor + "><u>" + next + "</u>" + after + "</color>";
    }

    private IEnumerator EndBattle(bool won)
    {
        finished = true;
        racing = false;

        resultText.text = won ? "YOU ESCAPED!" : "BUSTED!";
        resultText.gameObject.SetActive(true);

        yield return new WaitForSeconds(resultTime);

        if (MiniGameManager.Instance != null)
        {
            MiniGameManager.Instance.EndMinigame(won);
        }
        else
        {
            // The scene was opened on its own, without Main
            Debug.Log("Type battle finished, won: " + won);
        }
    }
}