using UnityEngine;
using System.Collections.Generic;
using System.Collections;
using DG.Tweening;
using System.Linq;
using TMPro;
public class FreeSpinManager : MonoBehaviour
{
    [SerializeField]
    mainLogic _slotManager;
    [SerializeField]
    SlotUiManager uiManager;
    [SerializeField]
    SlotCombinationCalculation slotCalulationHelper;
    [SerializeField]
    List<float> RotateStops = new List<float>();
    [SerializeField]
    internal int FreeSpinCount, freeSpinMoneyToGive;


    [SerializeField]
    internal List<float> freeSpinMoneyToGiveList = new List<float>();
    [SerializeField]
    RectTransform wheelTransform, mainWheelObj;
    internal bool FreeSpinRunning, isFreeSpinWheelRotating;
    [SerializeField]
    GameObject freeSpinObj, freeSpinTxtObj;
    [SerializeField]
    CanvasGroup freeSpinWheelGroup;
    [SerializeField]
    TextMeshProUGUI freeSpinText, freeSpinWintext;

    /// <summary>
    /// Start is called on the frame when a script is enabled just before
    /// any of the Update methods is called the first time.
    /// </summary>
    private void Start()
    {
        // RotateFreeSpinWheel();
    }

    void freeSpinMainEnable()
    {
        freeSpinObj.SetActive(true);
        freeSpinWheelGroup.alpha = 0;
        mainWheelObj.localScale = Vector3.zero;
        freeSpinWheelGroup.DOFade(1f, 0.5f).SetEase(Ease.OutQuad).OnComplete(() =>
         {
             mainWheelObj.DOScale(Vector3.one, 0.5f)
                 .SetEase(Ease.OutBack)
                 .OnComplete(() =>
                 {
                     RotateFreeSpinWheel();
                 });
         });

    }

    void RotateFreeSpinWheel()
    {
        isFreeSpinWheelRotating = true;
        float targetAngle = RotateStops[FreeSpinCount - 1];
        Sequence spinSequence = DOTween.Sequence();
        Debug.Log(targetAngle + " targetAngle" + (FreeSpinCount - 1));
        spinSequence.Append(
            wheelTransform
                .DORotate(new Vector3(0, 0, 720), 2f, RotateMode.FastBeyond360) // Continuous spin
                .SetEase(Ease.Linear)
        );

        spinSequence.Append(
            wheelTransform
                .DORotate(new Vector3(0, 0, -targetAngle), 2f, RotateMode.FastBeyond360)
                .SetEase(Ease.OutQuart)
                .OnComplete(() =>
                {
                    Debug.Log(targetAngle + " targetAngle" + FreeSpinCount);
                    isFreeSpinWheelRotating = false;
                    uiManager.showFreeSpinWinPopUp();
                    freeSpinWintext.text = "CONGRATULATIONS!!!" + "\n" + "YOU WIN " + FreeSpinCount + " FREE SPINS ";
                    freeSpinWheelGroup.DOFade(0f, 0.5f).SetEase(Ease.OutQuad);
                })
                );
    }

    internal float freeSpinTriggerCheck(float moneyToGive)
    {
        freeSpinMoneyToGiveList.Clear();
        float remaining = moneyToGive;
        System.Random rng = new System.Random();
        FreeSpinCount = Random.Range(2, 9);
        for (int i = 0; i < FreeSpinCount; i++)
        {
            var validOptions = _slotManager.moneyToGiveCombination.Where(x => x <= remaining).ToList();
            float selected = 0;
            if (validOptions.Count > 0)
            {
                validOptions = validOptions.OrderBy(x => rng.Next()).ToList();
                selected = validOptions.Take(3).OrderByDescending(x => x).First();
                remaining -= selected;
            }
            freeSpinMoneyToGiveList.Add(selected);
        }
        float total = freeSpinMoneyToGiveList.Sum();
        return total;

    }

    internal void StartFreeSpin()
    {
        StartCoroutine(StartFreeSpinRoutine());
    }

    IEnumerator StartFreeSpinRoutine()
    {
        yield return new WaitForSeconds(1f);
        uiManager.showFreeSpinPopUp();
        yield return new WaitForSeconds(1f);
        freeSpinMainEnable();
        _slotManager.isFreeSpin = false;
        isFreeSpinWheelRotating = true;
        yield return new WaitUntil(() => isFreeSpinWheelRotating == false);
        freeSpinTxtObj.gameObject.SetActive(true);
        freeSpinObj.SetActive(false);
        yield return new WaitForSeconds(2f);
        uiManager.setFreeSpinBg();
        if (freeSpinMoneyToGiveList.Count > 0)
        {
            FreeSpinCount = freeSpinMoneyToGiveList.Count;
            freeSpinMoneyToGiveList = freeSpinMoneyToGiveList.OrderBy(x => Random.value).ToList();
            for (int i = 0; i < freeSpinMoneyToGiveList.Count; i++)
            {
                FreeSpinRunning = true;
                _slotManager.FreeSpin(freeSpinMoneyToGiveList[i]);
                freeSpinText.text = (FreeSpinCount - 1).ToString();
                yield return new WaitUntil(() => FreeSpinRunning == false);
                yield return new WaitForSeconds(1f);
            }
        }
        freeSpinTxtObj.gameObject.SetActive(false);
        uiManager.setDefautBg();
    }


}
