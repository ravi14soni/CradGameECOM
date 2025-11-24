using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class RoomPrefabController : MonoBehaviour
{
    public Text entryFeeText;
    public Text winningAmountFeeText;
    public Button playButton;

    public float winningAmountFee = 0;
    public string storeEntryFee;

    public void SetPrefabData(string entryFee, int totalPlayer)
    {
        if (entryFee == "existing")
        {
            winningAmountFeeText.text = (winningAmountFee * totalPlayer).ToString("F2");
        }
        else
        {
            entryFeeText.text = entryFee;
            storeEntryFee = entryFee;
            float winningAmount = float.Parse(entryFee);
            winningAmountFee = winningAmount;
            winningAmountFeeText.text = (winningAmount * totalPlayer).ToString("F2");
        }
        playButton.onClick.RemoveAllListeners();
        playButton.onClick.AddListener(AddClickListner);
    }

    void AddClickListner()
    {
        LudoManager.instance.ClickOnPlayButton(storeEntryFee);
    }
}
