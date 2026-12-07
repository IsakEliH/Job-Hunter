using TMPro;
using UnityEngine;
using System.Collections;
using UnityEngine.UIElements;
using System.Threading;

public class SpeechBubble : MonoBehaviour
{
    
    private SpriteRenderer backgroundSpriteRender;
    private TextMeshPro textMeshPro;

    private float showTime = 5f;
    private Coroutine hideRoutine;


    private void Awake()
    {
        backgroundSpriteRender = transform.Find("Background").GetComponent<SpriteRenderer>();
        textMeshPro = transform.Find("Text").GetComponent<TextMeshPro>();

        textMeshPro.sortingOrder = 33;
        textMeshPro.sortingLayerID = default;
        SetVisible(false);
    }



    public void Setup(string text)
    {
        SetVisible(true);

        textMeshPro.SetText(text);
        textMeshPro.ForceMeshUpdate();
        Vector2 textSize = textMeshPro.GetRenderedValues(false);

        Vector2 padding = new Vector2(0.25f, 0.25f);
        backgroundSpriteRender.size = textSize + padding; 

        backgroundSpriteRender.transform.localPosition = new Vector3((backgroundSpriteRender.size.x / 2f) - 0.13f, 0f);

        if (hideRoutine != null) StopCoroutine(hideRoutine);
        hideRoutine = StartCoroutine(HideAfterDelay());

    }

    private IEnumerator HideAfterDelay()
    {
        yield return new WaitForSeconds(showTime);
        SetVisible(false);
        hideRoutine = null;
    }

    private void SetVisible(bool visible)
    {
        backgroundSpriteRender.gameObject.SetActive(visible);
        textMeshPro.gameObject.SetActive(visible);
    }
}
