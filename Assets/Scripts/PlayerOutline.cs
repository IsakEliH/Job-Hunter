using System.Collections;
using UnityEngine;

public class PlayerOutline : MonoBehaviour
{
    [SerializeField] private Material outlineMaterial;
    [SerializeField] private float thicknessInPixels = 1f;
    [SerializeField] private int blinkCount = 3;
    [SerializeField] private float blinkTime = 0.12f;

    private SpriteRenderer playerRenderer;
    private SpriteRenderer[] outlines;
    private bool outlineVisible = false;

    private readonly Vector2[] directions =
    {
        Vector2.up,
        Vector2.down,
        Vector2.left,
        Vector2.right
    };

    private void Awake()
    {
        playerRenderer = GetComponent<SpriteRenderer>();
        outlines = new SpriteRenderer[directions.Length];

        // Four white copies of the player, placed behind it
        for (int i = 0; i < directions.Length; i++)
        {
            GameObject outlineObject = new GameObject("Outline " + i);
            outlineObject.transform.SetParent(transform, false);

            SpriteRenderer outline = outlineObject.AddComponent<SpriteRenderer>();
            outline.sharedMaterial = outlineMaterial;
            outline.sortingLayerID = playerRenderer.sortingLayerID;
            outline.sortingOrder = playerRenderer.sortingOrder - 1;
            outline.enabled = false;

            outlines[i] = outline;
        }
    }

    private void LateUpdate()
    {
        if (outlineVisible)
        {
            SyncOutlines();
        }
    }

    // Uses real time, so it also works while the game is frozen
    public IEnumerator Blink()
    {
        for (int i = 0; i < blinkCount; i++)
        {
            SetOutlineVisible(true);
            yield return new WaitForSecondsRealtime(blinkTime);

            SetOutlineVisible(false);
            yield return new WaitForSecondsRealtime(blinkTime);
        }
    }

    private void SetOutlineVisible(bool visible)
    {
        outlineVisible = visible;

        if (visible)
        {
            SyncOutlines();
        }

        foreach (SpriteRenderer outline in outlines)
        {
            outline.enabled = visible;
        }
    }

    // Copy the player's current animation frame and move each copy one pixel out
    private void SyncOutlines()
    {
        Sprite sprite = playerRenderer.sprite;

        if (sprite == null)
        {
            return;
        }

        float offset = thicknessInPixels / sprite.pixelsPerUnit;

        for (int i = 0; i < outlines.Length; i++)
        {
            outlines[i].sprite = sprite;
            outlines[i].flipX = playerRenderer.flipX;
            outlines[i].flipY = playerRenderer.flipY;
            outlines[i].transform.localPosition = directions[i] * offset;
        }
    }
}