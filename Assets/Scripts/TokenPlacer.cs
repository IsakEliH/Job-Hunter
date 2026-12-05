using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;
using TMPro;
using System.Linq;


public class TokenPlacer : MonoBehaviour
{

    [SerializeField] private GameObject tokenPrefab;
    [SerializeField] private int numOfTokens = 1;
    [SerializeField] private TMP_Text tokenText;
    private bool isShaking;
    [SerializeField] private EnemyAI[] enemies;

    void Start()
    {
        updateCounter();
    }

    private void updateCounter()
    {
       tokenText.text = $"Tokens: {numOfTokens}"; 
    }

    private void dropToken()
    {
        if (numOfTokens <= 0)
        {
            if (!isShaking)
            {
               StartCoroutine(shakeText());
            }
            //Segja að það seu engin tokens eftir.
            return;
        }
        


        //Vector3 dropPosition = transform.position + Vector3.right * 0.5f;
        //GameObject token = Instantiate(tokenPrefab, dropPosition, Quaternion.identity);
        
        //Drops a token,  at this position,  with no rotation.
        GameObject token = Instantiate(tokenPrefab, transform.position, Quaternion.identity);
        
        

        // Skip empty enemy slots and sort the enemies by distance to the token.
        var closestFirst = enemies
            .Where(enemy => enemy != null)
            .OrderBy(enemy => (enemy.transform.position - token.transform.position).sqrMagnitude);


        // Give the closest enemy the first chance to take the token.
        foreach (EnemyAI enemy in closestFirst)
        {
            if (enemy.tryDistract(token))
            {
                numOfTokens--;
                updateCounter();
                return;
            }
        }



        // Remove the placed token if no enemy accepted it.
        Destroy(token);
    }

    void Update()
    {
        if (Keyboard.current.kKey.wasPressedThisFrame)
        {
            dropToken();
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
