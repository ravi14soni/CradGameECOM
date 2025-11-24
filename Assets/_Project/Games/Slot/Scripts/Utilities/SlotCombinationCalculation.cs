using System.Collections.Generic;
using UnityEngine;

public class SlotCombinationCalculation : MonoBehaviour
{
    public List<Symbol> symbols = new List<Symbol>();
    public int maxLines = 9;
    internal float targetWin = 200f;
    float betPerLine;
    [SerializeField]
    internal List<Symbol> bestSymbolCombo = new List<Symbol>();
    private float bestTotalWin = 0f;
    private int bestCount = int.MaxValue;
    [SerializeField]
    mainLogic slotLogic;
    /// <summary>
    /// Returns just the multiplier values from the best combination (legacy method).
    /// </summary>
    internal List<int> CombinationList(float money)
    {
        Debug.Log(money + " money" + " betperline" + betPerLine);
        betPerLine = slotLogic.currentBetPerLine;
        targetWin = money;
        bestSymbolCombo.Clear();
        bestTotalWin = 0f;
        bestCount = int.MaxValue;

        List<Symbol> greedySymbolCombo = GetGreedySymbolCombo(targetWin, betPerLine);
        float greedyTotalWin = Sum(greedySymbolCombo) * betPerLine;

        if (greedyTotalWin >= 0.95f * targetWin)
        {
            bestSymbolCombo = greedySymbolCombo;
            bestTotalWin = greedyTotalWin;
        }
        else
        {
            FindBestSymbolCombo(new List<Symbol>(), 0f);
        }

        // Debug.Log("Final Combo (multipliers): " + string.Join(", ", bestSymbolCombo.ConvertAll(s => s.Multiplier.ToString())));
        // Debug.Log("Final Total Win: " + bestTotalWin);
        return bestSymbolCombo.ConvertAll(s => s.Combination);
    }


    internal List<int> winningSymbolList()
    {
           return bestSymbolCombo.ConvertAll(s => s.ImageIndex);
    }
    
   
    internal List<Symbol> CombinationSymbols(float money)
    {
        // Make sure bestSymbolCombo is generated
        CombinationList(money);
        return bestSymbolCombo;
    }

    List<Symbol> GetGreedySymbolCombo(float targetWin, float betPerLine)
    {
        List<Symbol> result = new List<Symbol>();
        float currentTotalWin = 0f;

        while (result.Count < maxLines && currentTotalWin < targetWin)
        {
            bool added = false;
            foreach (var m in symbols)
            {
                float addedWin = m.Multiplier * betPerLine;
                if (currentTotalWin + addedWin <= targetWin)
                {
                    result.Add(m);
                    currentTotalWin += addedWin;
                    added = true;
                    break;
                }
            }

            if (!added) break;
        }

        return result;
    }

    void FindBestSymbolCombo(List<Symbol> currentCombo, float currentSum)
    {
        if (currentCombo.Count > maxLines || currentSum * betPerLine > targetWin)
            return;

        float currentTotalWin = currentSum * betPerLine;
        float currentDiff = Mathf.Abs(currentTotalWin - targetWin);
        float bestDiff = Mathf.Abs(bestTotalWin - targetWin);

        if (currentDiff < bestDiff || (Mathf.Approximately(currentDiff, bestDiff) && currentCombo.Count < bestCount))
        {
            bestTotalWin = currentTotalWin;
            bestSymbolCombo = new List<Symbol>(currentCombo);
            bestCount = currentCombo.Count;
        }

        foreach (var m in symbols)
        {
            currentCombo.Add(m);
            FindBestSymbolCombo(currentCombo, currentSum + m.Multiplier);
            currentCombo.RemoveAt(currentCombo.Count - 1);
        }
    }

    float Sum(List<Symbol> list)
    {
        float total = 0f;
        foreach (var s in list) total += s.Multiplier;
        return total;
    }

    [System.Serializable]
    public class Symbol
    {
        public int ImageIndex;
        public int Multiplier;
        public int Combination;
    }
}
