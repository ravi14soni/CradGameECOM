using UnityEngine;
using UnityEngine.EventSystems;
using DG.Tweening;

public class ButtonClickAnim : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    private Vector3 originalScale;
    private Tween scaleTween;

    [SerializeField] private float pressedScale = 0.9f;
    [SerializeField] private float tweenDuration = 0.1f;
    [SerializeField] private Ease easeType = Ease.OutQuad;

    private void Awake()
    {
        originalScale = transform.localScale;
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        scaleTween?.Kill();
        scaleTween = transform.DOScale(originalScale * pressedScale, tweenDuration).SetEase(easeType);
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        scaleTween?.Kill();
        scaleTween = transform.DOScale(originalScale, tweenDuration).SetEase(easeType);
    }
}
