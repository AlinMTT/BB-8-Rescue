using UnityEngine;
using UnityEngine.EventSystems;
using System.Collections;
[RequireComponent(typeof(SpriteRenderer),typeof(Collider2D))]
public class ShellCup : MonoBehaviour , IPointerClickHandler,
 IPointerEnterHandler, IPointerExitHandler
{
    public CasinoGameController controller;
    private SpriteRenderer spriteRenderer;
    private Vector3 currentBaseScale= Vector3.one;
    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }
    public void OnPointerClick(PointerEventData eventData)
    {
        if(eventData.button == PointerEventData.InputButton.Left)
        {
            controller.OnPlayerSelectCup(this);
        }
    }
    public void OnPointerEnter(PointerEventData eventData)
    {
        currentBaseScale = transform.localScale;
        transform.localScale = currentBaseScale * 1.1f;
        spriteRenderer.color = new Color(1f, 0.9f, 0.75f);
    }
    public void OnPointerExit(PointerEventData eventData)
    {
        transform.localScale = currentBaseScale;
        spriteRenderer.color = spriteRenderer.sortingOrder <4 ? 
        new Color(0.8f, 0.8f, 0.8f) : Color.white;
    }
    public void SetDepth(int sortingOrder, float scaleMultiplier)
    {
        spriteRenderer.sortingOrder = sortingOrder;
        transform.BaseScale = Vector3.one * scaleMultiplier;
        transform.localScale = Vector3.one * scaleMultiplier;
        spriteRenderer.color = sortingOrder < 4 ? new Color(0.8f, 0.8f, 0.8f) : Color.white;
    }
    public IEnumerator MoveAndLift(float yOffset, float zRotation, float duration)
    {
        Vector3 startPos = transform.position;
        Quaternion startRot = transform.rotation;
        Vector3 targetPos = startPos + new Vector3(0f, yOffset, 0f);
        Quaternion targetRot = Quaternion.Euler(0f, 0f, zRotation);

        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.SmoothStep(0f, 1f, elapsed / duration);
            transform.position = Vector3.Lerp(startPos, targetPos, t);
            transform.rotation = Quaternion.Lerp(startRot, targetRot, t);
            yield return null;
        }

        transform.position = targetPos;
        transform.rotation = targetRot;
    }
}
