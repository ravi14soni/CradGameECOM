using UnityEngine;
using DG.Tweening;
using TMPro;
using System;
using UnityEngine.UI;

public class SlotUiManager : MonoBehaviour
{
    [SerializeField]
    internal GameObject MainPopUpPanel,PayoutPanel;
    [SerializeField]
    mainLogic _SlotMainLogic;
    [SerializeField]
    internal Image mainUiBg;
    [SerializeField]
    Color defaultBgCol, freeSpinBgCol;
    [SerializeField]
    UiPopUpsBounce winPopUp;
    [SerializeField]
    UiPopUpsBounce lowBalancePopUp;
    [SerializeField]
    UiPopUpsBounce freeSpinPopUp;
    [SerializeField]
    UiPopUpsBounce freeSpinWinPopUp;
    [SerializeField]
    internal RectTransform ReelSpeedTrigger;
    [SerializeField]
    internal TextMeshProUGUI winTextPopUp;
    [SerializeField]
    internal TextMeshProUGUI mainWintext;
    [SerializeField]
    Button infoButton,infoCloseButton;
    
    /// <summary>
    /// Start is called on the frame when a script is enabled just before
    /// any of the Update methods is called the first time.
    /// </summary>
    private void Start()
    {

    }

    internal void SetReelSpeedPos(int i)
    {
        ReelSpeedTrigger.gameObject.SetActive(true);
       ReelSpeedTrigger.DOAnchorPosX(_SlotMainLogic.reels[i].localPosition.x, 0.5f);
    }
    
    internal void ShowWinPopup()
    {
        winPopUp.ShowPopup();
    }

    internal void ShowPayoutPanel()
    {
        PayoutPanel.SetActive(true);
    }

    internal void ClosePayoutPanel()
    {
        PayoutPanel.SetActive(false);
    }

    internal void ShowLowBalancePopUp()
    {
        lowBalancePopUp.ShowPopup();
    }

    internal void showFreeSpinPopUp()
    {
        freeSpinPopUp.ShowPopup();
    }

    internal void setDefautBg()
    {
        mainUiBg.DOColor(defaultBgCol, 0.25f).SetEase(Ease.OutQuad);
    }

    internal void setFreeSpinBg()
    {
        mainUiBg.DOColor(freeSpinBgCol, 0.25f).SetEase(Ease.OutQuad);
    }
    
    internal void showFreeSpinWinPopUp()
    {
        freeSpinWinPopUp.ShowPopup();
    }
}
