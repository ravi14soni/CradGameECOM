using UnityEngine;
using DG.Tweening;
public class UiPopUpsBounce : MonoBehaviour
{
    [SerializeField]
    RectTransform thisPopUp;
    [SerializeField]
    SlotUiManager uiManager;
    [SerializeField]
    bool kill;
    [SerializeField]
    float Delay,KillDelay;
    internal void ShowPopup()
    {
        DOVirtual.DelayedCall(Delay, () =>
        {
            uiManager.MainPopUpPanel.SetActive(true);
            thisPopUp.gameObject.SetActive(true);
            thisPopUp.localScale = Vector3.zero;
            thisPopUp.DOScale(Vector3.one, 0.25f).SetEase(Ease.OutBack).OnComplete(() =>
                {
                    if (kill)
                    {
                        DOVirtual.DelayedCall(KillDelay, () =>
                        {
                            thisPopUp.DOScale(Vector3.zero, 0.25f).SetEase(Ease.InBack).OnComplete(() =>
                                {
                                    thisPopUp.gameObject.SetActive(false);
                                    uiManager.MainPopUpPanel.SetActive(false);
                                });
                        });
                    }
                });
        });
    }
    

}
