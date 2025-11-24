using UnityEngine;
using DG.Tweening;

public class SymbolAnimation : MonoBehaviour
{
    [SerializeField]
    RectTransform MyTransform;
    [SerializeField]
    float bounceSpeed;
    
    internal void startAnimation()
    {
         MyTransform.DOScale(new Vector3(1.2f, 1.2f, 1.2f), 0.5f).SetLoops(-1, LoopType.Yoyo).SetEase(Ease.InOutSine);
    }


    internal void stopAnimation()
    {
        DOTween.Kill(MyTransform);
        MyTransform.localScale = Vector3.one;
    }


}
