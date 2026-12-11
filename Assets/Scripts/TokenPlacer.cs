using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;
using TMPro;
using System.Collections.Generic;
using System.Linq;
using UnityEngine.AI;


public class TokenPlacer : MonoBehaviour
{

    [SerializeField] private GameObject tokenPrefab;
    // [SerializeField] private int numOfTokens = 1;
    [SerializeField] private TMP_Text tokenText;
    private bool isShaking;
    [SerializeField] private EnemyAI[] enemies;
    private List<GameObject> waitingTokens = new List<GameObject>();
    private float timeUntilNextCheck;

    private IEnumerator Start()
    {
        yield return null;
        updateCounter();
    }

    private void updateCounter()
    {
       tokenText.text = $"Tokens: {TimeManager.Instance.TokenCount}"; 
    }

    public void pickToken()
    {
        // numOfTokens++;
        TimeManager.Instance.CollectToken();
        updateCounter();
    }

    private void dropToken()
    {
        // numOfTokens--;
        if (!TimeManager.Instance.TrySpendToken())
        {
            if (!isShaking)
            {
               StartCoroutine(shakeText());
            }
            //Segja að það seu engin tokens eftir.
            return;
        }      
        
        Vector3 feetPosition = transform.position + Vector3.down * 0.4f;
        //Drops a token,  at this position,  with no rotation.
        GameObject token = Instantiate(tokenPrefab, feetPosition, Quaternion.identity);
            
        AudioManager.Instance?.PlayTokenSound();

        waitingTokens.Add(token);
        // numOfTokens --;
        updateCounter();
        checkWaitingTokens();

    }

    void Update()
    {
        if (Time.timeScale == 0f)
        {
            return;
        }

        if (Keyboard.current.kKey.wasPressedThisFrame || Keyboard.current.qKey.wasPressedThisFrame)
        {
            dropToken();
        }

        timeUntilNextCheck -= Time.deltaTime;

        if (waitingTokens.Count > 0 && timeUntilNextCheck <= 0f)
        {
            checkWaitingTokens();
            timeUntilNextCheck = 0.2f;
        }
    }

    private void checkWaitingTokens()
    {
        for (int i = waitingTokens.Count - 1; i >= 0; i--)
        {
            GameObject token = waitingTokens[i];

            // Skip empty enemy slots and sort the enemies by distance to the token.
            var closestFirst = enemies
                .Where(enemy => enemy != null)
                .OrderBy(enemy => (enemy.transform.position - token.transform.position).sqrMagnitude);

            foreach (EnemyAI enemy in closestFirst)
            {
                if (enemy.tryDistract(token))
                {
                    waitingTokens.RemoveAt(i);
                    i--;
                    break;

                }
            }
        }
    }



    private IEnumerator shakeText()
    {

        //Shake the "Tokens remaining" text when player that has 0 tokens tries to use a token
        isShaking = true;

        RectTransform textTransform = tokenText.rectTransform;
        Vector2 originalPosition = textTransform.anchoredPosition;

        textTransform.anchoredPosition = originalPosition + Vector2.left * 5f;
        yield return new WaitForSecondsRealtime(0.05f);

        textTransform.anchoredPosition = originalPosition + Vector2.right * 5f;
        yield return new WaitForSecondsRealtime(0.05f);

        textTransform.anchoredPosition = originalPosition;
        isShaking = false;
    }


}
