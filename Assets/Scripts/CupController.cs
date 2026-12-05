using UnityEngine;
using System.Collections;   
 [RequireComponent(typeof(SpriteRenderer), typeof(Collider2D))]
public class CupController : MonoBehaviour
{
    public ShellGameManager gameManager;
    private SpriteRenderer spriteRenderer;
    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }
    private void OnMouseDown()
    {
        if (gameManager != null)
        {
            spriteRenderer.sortingOrder = sortingOrder + 1; // Bring the cup to the front when clicked
        }
    }
    public void SetDepth(int depth)
    {
        spriteRenderer.sortingOrder = depth;
        transform.localScale =Vector3.one * 1.2f; // Scale up the cup when clicked

    }
    public IEnumerator MoveVertical (float yOffset, float duration)
    {
        Vector3 startPosition = transform.position;
        Vector3 targetPosition = startPosition + new Vector3(0, yOffset, 0);
        float elapsedTime = 0f;

        while (elapsedTime < duration)
        {
            float t = elapsedTime / duration;
            transform.position = Vector3.Lerp(startPosition, targetPosition, t);
            elapsedTime += Time.deltaTime;
            yield return null;
        }

        transform.position = targetPosition; // Ensure the final position is set
    }

}
