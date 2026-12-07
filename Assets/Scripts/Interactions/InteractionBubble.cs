using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UIElements;

public class InteractionBubble : MonoBehaviour
{
    
    private SpriteRenderer backgroundSpriteRender;
    private TextMeshPro textMeshPro;


    private void Awake()
    {
        backgroundSpriteRender = transform.Find("Background").GetComponent<SpriteRenderer>();
        textMeshPro = transform.Find("Text").GetComponent<TextMeshPro>();

        textMeshPro.sortingOrder = 33;
        textMeshPro.sortingLayerID = default;
    }


    public void Setup(string text)
    {
        textMeshPro.SetText(text);
        textMeshPro.ForceMeshUpdate();
        Vector2 textSize = textMeshPro.GetRenderedValues(false);

        Vector2 padding = new Vector2(0.25f, 0.25f);
        backgroundSpriteRender.size = textSize + padding; 

        backgroundSpriteRender.transform.localPosition = new Vector3((backgroundSpriteRender.size.x / 2f) - 0.13f, 0f);

    }
    
}
