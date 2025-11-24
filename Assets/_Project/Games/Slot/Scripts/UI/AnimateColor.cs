using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

public class AnimateColor : MonoBehaviour
{
    [SerializeField] private Image _image;
    [SerializeField] private bool useRandomColor = true;
    [SerializeField] private Color fixedTargetColor = Color.red;
    [SerializeField] private float duration = 1f;

    private Tween colorTween;

    private void OnEnable()
    {
        if (_image == null)
            _image = GetComponent<Image>();

        StartColorAnimation();
    }

    private void OnDisable()
    {
        colorTween?.Kill();
    }

    private void StartColorAnimation()
    {
        AnimateNextColor();
    }

    private void AnimateNextColor()
    {
        if (!gameObject.activeInHierarchy) return;

        Color target = useRandomColor
            ? Random.ColorHSV(0f, 1f, 0.6f, 1f, 0.6f, 1f)
            : fixedTargetColor;

        colorTween = _image.DOColor(target, duration).SetEase(Ease.Linear).OnComplete(() =>
        {
            if (useRandomColor)
                AnimateNextColor(); 
            else
                AnimateNextColor(); 
        });
    }
}
