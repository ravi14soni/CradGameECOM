using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;
using TMPro;
using UnityEngine.UI;
using DG.Tweening;
using System.Collections.Generic;
using System.Collections;
using System.Linq;
using System;
using Random = UnityEngine.Random;
using System.Text;

public class mainLogic : MonoBehaviour
{
    public enum BoardLayout
    {
        Layout3x3,
        Layout3x4,
        Layout3x5,
        Layout4x4,
        Layout4x5,
        Layout5x5,
        Layout6x5,
        Layout6x6
    }
    public BoardLayout MyBoardLayout;
    [SerializeField]
    Image[] allReelImages;
    [SerializeField]
    int row, coloumn;
    [SerializeField]
    internal int highestPayout;
    [SerializeField]
    internal RectTransform[] reels;
    [SerializeField]
    Button maxBet;
    [SerializeField]
    private List<int[]> Lines = new List<int[]>();
    internal int LinesCount;
    [SerializeField]
    private List<Sprite> ImageRef = new List<Sprite>();
    [SerializeField] private Sprite wildIm, scatterIm;
    [SerializeField] private List<ImageGroup> tempImages = new List<ImageGroup>();
    [SerializeField] private Toggle[] lineToggles;
    private List<Tweener> reelTweens = new List<Tweener>();
    [SerializeField] private float reelMoveDistance = 500f;
    [SerializeField] float spinSpeed = 2f;
    [SerializeField] float stopFallDuration = 0.5f;
    [SerializeField] float initialYPos = 0f;
    float MainBalance;

    bool reelsHasStopped;
    [SerializeField]
    GameObject linerenderer;
    [SerializeField]
    RectTransform reelParent;
    [SerializeField]
    private float xdistance, ydistance;
    internal float moneyToGive;
    List<GameObject> instantiaedLines = new List<GameObject>();
    [SerializeField]
    internal Button spinButton;
    [SerializeField]
    internal Button stopAutoSpinButton;
    [SerializeField]
    internal Button startAutoSpinButton;
    [SerializeField]
    internal Animator BetButtonAnim;
    [SerializeField]
    private TextMeshProUGUI betText, betPerLineText, resultSummary, freeSpinCountText,userWalletText;
    [SerializeField]
    private Button exitButton, plusBet, minuBet;
    [SerializeField]
    float reelStopGap, reelStartGap;
    public GameObject disableTouch;
    [SerializeField]
    private int[] betsData;
    internal int currentBet;
    internal float currentBetPerLine;
    int betCounter;
    [SerializeField]
    TMP_InputField moneyReturnField;
    [SerializeField]
    int wildSymbol, placeHolder, scatterSymbol;
    string lineDetails, summaryDetails;
    [SerializeField]
    List<lineData> currentLines = new List<lineData>();
    [SerializeField]
    float BoardgenerationFrequency = 3000;
    List<int> fillLinesIndex = new List<int>();
    List<int> lineSize = new List<int>();
    [SerializeField] List<int> winningImages = new List<int>();
    [SerializeField] List<int> losingImages = new List<int>();
    [SerializeField] internal List<float> moneyToGiveCombination = new List<float>();
    private Dictionary<float, List<int[,]>> rtpBoardCache = new Dictionary<float, List<int[,]>>();
    [SerializeField]
    private SlotSocketIOManager _SocketManager;
    bool boardFound;
    [SerializeField]
    SlotCombinationCalculation slotCalulationHelper;
    [SerializeField]
    SlotUiManager uiManager;
    [SerializeField]
    SlotAudioManager audioManager;
    [SerializeField]
    FreeSpinManager freeSpinmanager;
    [SerializeField]
    int moneytogivedummy;
    internal bool isAutoSpinStarted;
    float FinalPayout, basePayout, correctFreeSPinpayout;
    string currentSlotId;

    [SerializeField]
    float lineXStartPosition, lineYStartPosition, lineXPointsDistance, lineYPointsDistance;
    internal bool isFreeSpin;
    [SerializeField] int freeSpinChanceTrigger,reelSpeedTrigger;
    public bool animateLine = true;

    private void Start()
    {
        Application.targetFrameRate = 60;
        // spinButton.onClick.AddListener(startSpin);
        exitButton.onClick.AddListener(quitApplication);
        plusBet.onClick.AddListener(() => setBetsData(true));
        minuBet.onClick.AddListener(() => setBetsData(false));
        startAutoSpinButton.onClick.AddListener(startAutoSpin);
        stopAutoSpinButton.onClick.AddListener(stopAutoSpin);
        maxBet.onClick.AddListener(setMaxBet);
        moneyReturnField.onEndEdit.AddListener(moneyRangeAdjust);
        //List<float> rtpValues = new List<float>();
        //for (float i = 0.1f; i < 5.0f; i += 0.1f)
        //{
        //    rtpValues.Add(i);
        //}

        //for (int i = 0; i < rtpValues.Count; i++)
        //{
        //    fillreelsResultImages(rtpValues[i]);
        //}

        ///audio ///
        plusBet.onClick.AddListener(audioManager.PlayButtonClickAudio);
        minuBet.onClick.AddListener(audioManager.PlayButtonClickAudio);
        maxBet.onClick.AddListener(audioManager.PlayButtonClickAudio);
        startAutoSpinButton.onClick.AddListener(audioManager.PlayButtonClickAudio);
        stopAutoSpinButton.onClick.AddListener(audioManager.PlayButtonClickAudio);
        initializeLinesContent();
    }
    
    void reelsShuffleAllImages()
    {
        for (int i = 0; i < allReelImages.Length; i++)
        {
            for (int j = 0; j < allReelImages.Length; j++)
            {
                int k = Random.Range(0, ImageRef.Count);
                allReelImages[i].sprite = ImageRef[k];
            }
        }
    }
    void setMaxBet()
    {
        currentBet = betsData[betsData.Length - 1];
        betText.text = currentBet.ToString();

        currentBetPerLine = currentBet / (float)Lines.Count;
        betPerLineText.text = currentBetPerLine.ToString("F2");
        SetMoneyToGiveCombinationList();
    }
    internal void SetSlotID(string slotId)
    {
        currentSlotId = slotId;
        Debug.Log(slotId);
    }

    internal string GetSlotID()
    {
        return currentSlotId;
    }
    internal void SetMainBalance(float balance)
    {
        MainBalance = balance;
        userWalletText.text = MainBalance.ToString("f2");
    }

    internal float GetMainBalance()
    {
        return MainBalance;
    }

    internal void SetMoneyToGive(float winAmount)
    {
        moneyToGive = winAmount;

    }

    void setBetsData(bool betOperator)
    {
        if (betOperator)
        {
            betCounter++;
            if (betCounter > betsData.Length - 1)
                betCounter = 0;
        }
        else
        {
            betCounter--;
            if (betCounter < 0)
                betCounter = betsData.Length - 1;
        }

        currentBet = betsData[betCounter];
        betText.text = currentBet.ToString();
        currentBetPerLine = currentBet / (float)Lines.Count;
        SetMoneyToGiveCombinationList();
        betPerLineText.text = currentBetPerLine.ToString("F2");
        float maxWin = currentBetPerLine * highestPayout * Lines.Count;
    }

    void SetMoneyToGiveCombinationList()
    {
        moneyToGiveCombination.Clear();
        foreach (var symbol in slotCalulationHelper.symbols)
        {
            float amount = currentBetPerLine * symbol.Multiplier;
            moneyToGiveCombination.Add(amount);
        }
    }

    void moneyRangeAdjust(string value)
    {
        if (float.TryParse(moneyReturnField.text, out float parsedValue))
        {
            moneyToGive = parsedValue == 0 ? 0 : Mathf.Clamp(parsedValue, 3, 45);
            moneyReturnField.text = moneyToGive.ToString();
        }
        else
        {


            moneyToGive = 0;
        }
    }

    void initializeLinesContent()
    {
        switch (MyBoardLayout)
        {
            case BoardLayout.Layout3x5:
                Lines.Add(new int[] { 0, 0, 0, 0, 0 }); // Line 1: Straight top
                Lines.Add(new int[] { 0, 1, 0, 1, 0 }); // Line 2: Zigzag starting from top
                Lines.Add(new int[] { 0, 1, 2, 1, 0 }); // Line 3: V shape

                // --- Start from Row 1 ---
                Lines.Add(new int[] { 1, 1, 1, 1, 1 }); // Line 4: Straight middle
                Lines.Add(new int[] { 1, 0, 1, 2, 1 }); // Line 5: M shape
                Lines.Add(new int[] { 1, 2, 1, 0, 1 }); // Line 6: W shape

                // --- Start from Row 2 ---
                Lines.Add(new int[] { 2, 2, 2, 2, 2 }); // Line 7: Straight bottom
                Lines.Add(new int[] { 2, 1, 2, 1, 2 }); // Line 8: Zigzag starting from bottom
                Lines.Add(new int[] { 2, 1, 0, 1, 2 }); // Line 9: Inverted V shape
                break;
            case BoardLayout.Layout3x4:
                Lines.Add(new int[] { 0, 0, 0, 0 }); // Line 1: Top horizontal
                Lines.Add(new int[] { 1, 1, 1, 1 }); // Line 2: Middle horizontal
                Lines.Add(new int[] { 2, 2, 2, 2 }); // Line 3: Bottom horizontal

                Lines.Add(new int[] { 0, 1, 2, 1 }); // Line 4: V shape
                Lines.Add(new int[] { 2, 1, 0, 1 }); // Line 5: Inverted V

                Lines.Add(new int[] { 0, 1, 0, 1 }); // Line 6: Zigzag from top
                Lines.Add(new int[] { 2, 1, 2, 1 }); // Line 7: Zigzag from bottom

                Lines.Add(new int[] { 1, 0, 1, 2 }); // Line 8: M shape
                Lines.Add(new int[] { 1, 2, 1, 0 }); // Line 9: W shape
                break;
            case BoardLayout.Layout4x5:
                Lines.Add(new int[] { 0, 0, 0, 0, 0 }); // Line 1: Top row
                Lines.Add(new int[] { 1, 1, 1, 1, 1 }); // Line 2: 2nd row
                Lines.Add(new int[] { 2, 2, 2, 2, 2 }); // Line 3: 3rd row
                Lines.Add(new int[] { 3, 3, 3, 3, 3 }); // Line 4: Bottom row

                Lines.Add(new int[] { 0, 1, 2, 3, 3 }); // Line 5: Diagonal down
                Lines.Add(new int[] { 3, 2, 1, 0, 0 }); // Line 6: Diagonal up
                Lines.Add(new int[] { 0, 1, 0, 1, 0 }); // Line 7: Zigzag top
                Lines.Add(new int[] { 3, 2, 3, 2, 3 }); // Line 8: Zigzag bottom
                Lines.Add(new int[] { 1, 2, 3, 2, 1 }); // Line 9: V shape
                Lines.Add(new int[] { 2, 1, 0, 1, 2 }); // Line 10: Inverted V

                Lines.Add(new int[] { 0, 1, 1, 1, 0 }); // Line 11: Shallow U
                Lines.Add(new int[] { 3, 2, 2, 2, 3 }); // Line 12: Shallow inverted U

                break;
            case BoardLayout.Layout4x4:
                Lines.Add(new int[] { 0, 0, 0, 0 }); // Line 1: Top row
                Lines.Add(new int[] { 1, 1, 1, 1 }); // Line 2: Second row
                Lines.Add(new int[] { 2, 2, 2, 2 }); // Line 3: Third row
                Lines.Add(new int[] { 3, 3, 3, 3 }); // Line 4: Bottom row

                Lines.Add(new int[] { 0, 1, 2, 3 }); // Line 5: Diagonal TL to BR
                Lines.Add(new int[] { 3, 2, 1, 0 }); // Line 6: Diagonal BL to TR

                Lines.Add(new int[] { 0, 1, 0, 1 }); // Line 7: Zigzag (Top-Start)
                Lines.Add(new int[] { 3, 2, 3, 2 }); // Line 8: Zigzag (Bottom-Start)
                Lines.Add(new int[] { 1, 2, 1, 2 }); // Line 9: Wave (Middle Zigzag)
                Lines.Add(new int[] { 2, 1, 2, 1 }); // Line 10: Reverse Wave
                break;
            case BoardLayout.Layout5x5:
                Lines.Add(new int[] { 0, 0, 0, 0, 0 }); // Line 1: Top row
                Lines.Add(new int[] { 1, 1, 1, 1, 1 }); // Line 2: 2nd row
                Lines.Add(new int[] { 2, 2, 2, 2, 2 }); // Line 3: Middle row
                Lines.Add(new int[] { 3, 3, 3, 3, 3 }); // Line 4: 4th row
                Lines.Add(new int[] { 4, 4, 4, 4, 4 }); // Line 5: Bottom row

                Lines.Add(new int[] { 0, 1, 2, 3, 4 }); // Line 6: Diagonal down (top-left to bottom-right)
                Lines.Add(new int[] { 4, 3, 2, 1, 0 }); // Line 7: Diagonal up (bottom-left to top-right)

                Lines.Add(new int[] { 0, 1, 0, 1, 0 }); // Line 8: Zigzag top
                Lines.Add(new int[] { 4, 3, 4, 3, 4 }); // Line 9: Zigzag bottom

                Lines.Add(new int[] { 1, 2, 3, 2, 1 }); // Line 10: V shape
                Lines.Add(new int[] { 3, 2, 1, 2, 3 }); // Line 11: Inverted V

                Lines.Add(new int[] { 0, 2, 4, 2, 0 }); // Line 12: W shape
                Lines.Add(new int[] { 4, 2, 0, 2, 4 }); // Line 13: M shape

                Lines.Add(new int[] { 2, 1, 2, 3, 2 }); // Line 14: Wave/Crown pattern
                break;
        }
        LinesCount = Lines.Count;
        currentBet = betsData[betCounter];
        betText.text = currentBet.ToString();
        currentBetPerLine = currentBet / (float)Lines.Count;
        foreach (var symbol in slotCalulationHelper.symbols)
        {
            float amount = currentBetPerLine * symbol.Multiplier;
            moneyToGiveCombination.Add(amount);
        }
        betPerLineText.text = currentBetPerLine.ToString("F2");

        float maxWin = currentBetPerLine * highestPayout * Lines.Count;


    }

    public void startSpin()
    {
        _SocketManager.recievedResponse = false;
        uiManager.mainWintext.text = "";
        stopAllAnimation();
        StartCoroutine(startSpining());
    }

    IEnumerator startSpining()
    {
        reelsHasStopped = false;
        spinButton.interactable = false;
        disableTouch.SetActive(true);
        FinalPayout = 0;
        isFreeSpin = false;
        for (int i = 0; i < instantiaedLines.Count; i++)
        {
            GameObject.Destroy(instantiaedLines[i]);
        }
        instantiaedLines.Clear();
        resultSummary.text = "Generating Board Combinations";
        for (int i = 0; i < reels.Length; i++)
        {
            Tweener t = reels[i].DOAnchorPosY(reelMoveDistance, spinSpeed).SetEase(Ease.Linear).SetLoops(-1, LoopType.Restart);
            reelTweens.Add(t);
            yield return new WaitForSeconds(reelStartGap);
        }
       _SocketManager.recievedResponse = true;
        yield return new WaitUntil(() => _SocketManager.recievedResponse);
       // moneyToGive = moneytogivedummy;
        yield return new WaitForSeconds(0.5f);

        if (moneyToGive > currentBet * highestPayout * Lines.Count)
        {
            moneyToGive = currentBet * highestPayout * Lines.Count;
        }
        float rtp = moneyToGive / currentBet;
        int freeSpinTrigger = Random.Range(0, 30);
        if (freeSpinTrigger <= freeSpinChanceTrigger)
        {
            isFreeSpin = true;
            basePayout = moneyToGiveCombination
           .Where(x => x <= moneyToGive).OrderBy(x => Random.value).FirstOrDefault();
            float freeSpinPayout = moneyToGive - basePayout;
            Debug.Log(freeSpinPayout + " freeSpinpayout");
            correctFreeSPinpayout = freeSpinmanager.freeSpinTriggerCheck(freeSpinPayout);
            Debug.Log("basePayout " + basePayout + "freeSpinPayout " + correctFreeSPinpayout);
        }
        else
        {
            basePayout = moneyToGive;
            Debug.Log("basePayout " + basePayout + "freeSpinPayout " + correctFreeSPinpayout);
        }



        StartCoroutine(fillReelsResultImages(rtp, basePayout,false));
        yield return new WaitUntil(() => boardFound);
        StartCoroutine(StopAllReels());
        yield return new WaitUntil(() => reelsHasStopped);
        fillLines();
        yield return new WaitForSeconds(0.6f);
        if (isFreeSpin)
        {
            yield return new WaitForSeconds(1f);
            freeSpinmanager.StartFreeSpin();
        }
        if (!isAutoSpinStarted && !isFreeSpin)
        {
            spinButton.interactable = true;

            disableTouch.SetActive(false);
        }
        if (isAutoSpinStarted && !isFreeSpin)
        {
            yield return new WaitForSeconds(2f);
            if (isAutoSpinStarted)
            {
                _SocketManager.PutBet();
            }
        }
    }

    internal void FreeSpin(float amount)
    {
        uiManager.mainWintext.text = "";
        stopAllAnimation();
        StartCoroutine(startFreeSpining(amount));
    }

    IEnumerator startFreeSpining(float winAmount)
    {
        reelsHasStopped = false;
        spinButton.interactable = false;
        disableTouch.SetActive(true);
        FinalPayout = 0;

        for (int i = 0; i < instantiaedLines.Count; i++)
        {
            GameObject.Destroy(instantiaedLines[i]);
        }
        instantiaedLines.Clear();
        resultSummary.text = "Generating Board Combinations";
        for (int i = 0; i < reels.Length; i++)
        {
            Tweener t = reels[i].DOAnchorPosY(reelMoveDistance, spinSpeed).SetEase(Ease.Linear).SetLoops(-1, LoopType.Restart);
            reelTweens.Add(t);
            yield return new WaitForSeconds(reelStartGap);
        }
        randomFillReelsImages();
        yield return new WaitForSeconds(0.5f);
        float rtp = winAmount / currentBet;
        StartCoroutine(fillReelsResultImages(rtp, winAmount,true));
        yield return new WaitUntil(() => boardFound);
        StartCoroutine(StopAllReels());
        yield return new WaitUntil(() => reelsHasStopped);
        fillLines();
        yield return new WaitForSeconds(0.6f);
        freeSpinmanager.FreeSpinRunning = false;
        freeSpinmanager.FreeSpinCount--;
        if (!isAutoSpinStarted && freeSpinmanager.FreeSpinCount == 0)
        {
            spinButton.interactable = true;

            disableTouch.SetActive(false);
        }
        if (isAutoSpinStarted && freeSpinmanager.FreeSpinCount == 0)
        {
            yield return new WaitForSeconds(2f);
            if (isAutoSpinStarted)
            {
                _SocketManager.PutBet();
            }
        }
    }


    void startAutoSpin()
    {
        _SocketManager.PutBet();
        isAutoSpinStarted = true;
        stopAutoSpinButton.interactable = true;
        stopAutoSpinButton.gameObject.SetActive(true);
        spinButton.interactable = false;
    }
    void stopAutoSpin()
    {

        isAutoSpinStarted = false;
        stopAutoSpinButton.gameObject.SetActive(false);
        if (reelsHasStopped && !isFreeSpin)
        {
            disableTouch.SetActive(false);
            spinButton.interactable = true;
        }
    }

    IEnumerator StopAllReels()
    {
        for (int i = 0; i < reels.Length; i++)
        {
            yield return StartCoroutine(reelStopIllusion(i));
            reelTweens[i]?.Kill();
            RectTransform reel = reels[i];
            reel.DOAnchorPosY(initialYPos, stopFallDuration).SetEase(Ease.OutBounce);
            yield return new WaitForSeconds(reelStopGap);
        }
        reelsHasStopped = true;
        reelTweens.Clear();
    }

    IEnumerator reelStopIllusion(int i)
    {
        int trigger = Random.Range(1, 20);
        if (trigger <= reelSpeedTrigger)
        {
            uiManager.SetReelSpeedPos(i);
            yield return new WaitForSeconds(2f);
            uiManager.ReelSpeedTrigger.gameObject.SetActive(false);
        }
        else
        {
            yield return null;
        }
        
    }

    void fillLines()
    {
        for (int i = 0; i < fillLinesIndex.Count; i++)
        {
            int[] linesPos = Lines[fillLinesIndex[i]];
            LineRenderer lineObject = Instantiate(linerenderer, reelParent).GetComponent<LineRenderer>();
            lineObject.positionCount = linesPos.Length;

            Color randomColor = Random.ColorHSV(0f, 1f, 0.7f, 1f, 0.8f, 1f);
            lineObject.startColor = randomColor;
            lineObject.endColor = randomColor;
            lineObject.useWorldSpace = false;
            Vector3[] linePoints = new Vector3[linesPos.Length];
            for (int col = 0; col < linesPos.Length; col++)
            {
                int row = linesPos[col];
                float x = lineXStartPosition + col * lineXPointsDistance;
                float y = lineYStartPosition - row * lineYPointsDistance;
                linePoints[col] = new Vector3(x, y, 0);

                if (col < lineSize[i])
                    tempImages[row].symbolAnim[col].startAnimation();
            }

            if (animateLine)
            {
                StartCoroutine(AnimateLine(lineObject, linePoints, 0.1f)); // You can tweak duration
            }
            else
            {
                for (int col = 0; col < linePoints.Length; col++)
                {
                    lineObject.SetPosition(col, linePoints[col]);
                }
            }

            instantiaedLines.Add(lineObject.gameObject);
        }

        if (FinalPayout > 0)
        {
            uiManager.ShowWinPopup();
            uiManager.winTextPopUp.text = FinalPayout.ToString("f2");
            uiManager.mainWintext.text = FinalPayout.ToString("f2");
        }

        
    }

    IEnumerator AnimateLine(LineRenderer line, Vector3[] positions, float durationPerSegment)
    {
        line.positionCount = 1;
        line.SetPosition(0, positions[0]);

        for (int i = 1; i < positions.Length; i++)
        {
            Vector3 start = positions[i - 1];
            Vector3 end = positions[i];
            float t = 0;
            line.positionCount = i + 1;

            while (t < 1f)
            {
                t += Time.deltaTime / durationPerSegment;
                Vector3 lerped = Vector3.Lerp(start, end, t);
                line.SetPosition(i, lerped);
                yield return null;
            }
            line.SetPosition(i, end);
        }
    }



    private IEnumerator fillReelsResultImages(float rtp, float moneyToGiveRound, bool freeSpinInstance)
    {

        boardFound = false;
        currentLines.Clear();
        List<int> allImages = new List<int>();
        for (int i = 0; i < ImageRef.Count; i++)
        {
            allImages.Add(i);
        }
        int imageLimit = (int)(7 - rtp);
        int scatterSymbols = Random.Range(3, 5);
        placeHolder = ImageRef.Count + 1;
        wildSymbol = placeHolder + 1;
        scatterSymbol = wildSymbol + 1;
        if (moneyToGiveRound > 0)
        {
            losingImages.Clear();
            int[] multipliers = { 3, 4, 5 };
            int maxCount = Lines.Count;
            List<int> bestCount = new List<int> { 0, 0, 0 };
            bool cacheUsed = false;
            if (rtpBoardCache.TryGetValue(rtp, out List<int[,]> cachedBoards) && cachedBoards.Count > 0)
            {
               
                bool useCached = false;
                float cacheUseChance;
                if (rtp < 1.5f)
                {
                    cacheUseChance = 0.2f;
                }
                else if (rtp < 2.0f)
                {
                    cacheUseChance = 0.3f;
                }
                else if (rtp < 2.5f)
                {
                    cacheUseChance = 0.4f;
                }
                else
                {
                    cacheUseChance = 0.5f;
                }
                if (Random.value < cacheUseChance)
                {
                    useCached = false;
                }

                if (useCached)
                {
                    cacheUsed = true;
                    int[,] cachedBoard = cachedBoards[Random.Range(0, cachedBoards.Count)];
                    Debug.Log("board loaded from cache");
                    applyBoardToUI(cachedBoard);
                    FinalPayout = CheckWinningLines(cachedBoard);
                    uiManager.mainWintext.text = FinalPayout.ToString("f2");
                    if (FinalPayout != 0 && freeSpinmanager.FreeSpinCount == 0)
                    {
                        _SocketManager.sendPayout(FinalPayout);
                    }
                    resultSummary.text = summaryDetails;
                    boardFound = true;
                    yield break;
                }
            }
            float bestWin = 0;
            float closestDiff = float.MaxValue;

            List<int> bestCombination = slotCalulationHelper.CombinationList(moneyToGiveRound);
            List<int> winningSymbol = slotCalulationHelper.winningSymbolList();
            float tolerance = 0;
            float incrementTolerance = 0;
            int[,] board = new int[row, coloumn];

            for (int b = 0; b < slotCalulationHelper.symbols.Count; b++)
            {

                if (!winningSymbol.Contains(slotCalulationHelper.symbols[b].ImageIndex) && !losingImages.Contains(slotCalulationHelper.symbols[b].ImageIndex))
                {
                    losingImages.Add(slotCalulationHelper.symbols[b].ImageIndex);
                }
            }
            for (int rtpLoop = 0; rtpLoop < BoardgenerationFrequency; rtpLoop++)
            {

                if (rtpLoop % 20 == 0)
                    yield return null;


                List<int> availableIndexes = Enumerable.Range(0, Lines.Count).ToList();
                for (int i = 0; i < availableIndexes.Count; i++)
                {
                    int rand = Random.Range(i, availableIndexes.Count);
                    (availableIndexes[i], availableIndexes[rand]) = (availableIndexes[rand], availableIndexes[i]);
                }

                for (int i = 0; i < bestCombination.Count; i++)
                {
                    lineData line = new lineData();
                    line.lineIndex = availableIndexes[i];
                    line.linePositions = Lines[line.lineIndex];
                    line.symbol = slotCalulationHelper.bestSymbolCombo[i].ImageIndex;
                    line.comination = bestCombination[i];
                    currentLines.Add(line);

                }

                currentLines.Sort((a, b) => b.comination.CompareTo(a.comination));

                for (int i = 0; i < row; i++)
                {
                    for (int col = 0; col < coloumn; col++)
                    {

                        board[i, col] = placeHolder;
                    }
                }

                float wildFrequency = Random.Range(1, 5);
                int wildNum = 0;
                for (int i = 0; i < currentLines.Count; i++)
                {
                    for (int col = 0; col < currentLines[i].comination; col++)
                    {
                        if (board[currentLines[i].linePositions[col], col] == placeHolder)
                        {
                            board[currentLines[i].linePositions[col], col] = currentLines[i].symbol;
                        }
                        else
                        {
                            float chance = Random.Range(0f, 5f);
                            if (chance < rtp)
                            {

                                for (int j = 0; j < currentLines[i].comination; j++)
                                {

                                    board[currentLines[i].linePositions[j], j] = currentLines[i].symbol;
                                }
                            }
                            break;
                        }
                    }
                }


                for (int i = 0; i < currentLines.Count; i++)
                {
                    for (int col = 1; col < currentLines[i].comination; col++)
                    {
                        if (board[currentLines[i].linePositions[col], col] != currentLines[i].symbol)
                        {
                            if (wildNum <= wildFrequency)
                            {
                                wildNum++;
                                board[currentLines[i].linePositions[col], col] = wildSymbol;
                            }
                            else
                            {
                                board[currentLines[i].linePositions[col], col] = currentLines[i].symbol;
                            }
                        }
                    }
                }



                float currentPayout = CheckWinningLines(board);
                int imgIndex = 0;
                incrementTolerance++;
                if (incrementTolerance >= 200)
                {
                    tolerance++;
                }

                if (currentPayout <= moneyToGiveRound && Mathf.Abs(currentPayout - moneyToGiveRound) <= tolerance)
                {
                    FinalPayout = currentPayout;
                    Debug.Log("Tolerance check : " + currentPayout + "   " + moneyToGive + "  " + tolerance);
                    if (FinalPayout != 0)
                    {
                        if (!freeSpinInstance)
                        {
                            if (!isFreeSpin)
                            {
                                _SocketManager.sendPayout(FinalPayout);
                            }
                            else
                            {
                                _SocketManager.sendPayout(basePayout + correctFreeSPinpayout);
                                SetMainBalance(MainBalance + FinalPayout);
                            }
                        }
                        else
                        {
                            SetMainBalance(MainBalance + FinalPayout);
                        }
                    }

                    if (isFreeSpin)
                    {
                        List<Vector2Int> placeholderPositions = new List<Vector2Int>();

                        for (int i = 0; i < row; i++)
                        {
                            for (int col = 0; col < coloumn; col++)
                            {
                                if (board[i, col] == placeHolder)
                                {
                                    placeholderPositions.Add(new Vector2Int(i, col));
                                    board[i, col] = losingImages[imgIndex];
                                    imgIndex++;
                                    if (imgIndex >= losingImages.Count)
                                    {
                                        imgIndex = Random.Range(0, losingImages.Count);
                                    }
                                }
                            }
                        }
                        System.Random rng = new System.Random();
                        placeholderPositions = placeholderPositions.OrderBy(x => rng.Next()).ToList();
                        for (int i = 0; i < scatterSymbols && i < placeholderPositions.Count; i++)
                        {
                            Vector2Int pos = placeholderPositions[i];
                            board[pos.x, pos.y] = scatterSymbol;
                        }

                    }
                    else
                    {
                        for (int i = 0; i < row; i++)
                        {
                            for (int col = 0; col < coloumn; col++)
                            {
                                if (board[i, col] == placeHolder)
                                {
                                    board[i, col] = losingImages[imgIndex];
                                    imgIndex++;
                                    if (imgIndex >= losingImages.Count)
                                    {
                                        imgIndex = Random.Range(0, losingImages.Count);
                                    }
                                }
                            }
                        }
                    }
                    int[,] finalBoard = new int[row, coloumn];
                    Array.Copy(board, finalBoard, board.Length);

                    if (!rtpBoardCache.ContainsKey(rtp))
                        rtpBoardCache[rtp] = new List<int[,]>();
                    string boardString = "Board Layout:\n";
                    int rows = board.GetLength(0);
                    int cols = board.GetLength(1);
                    for (int i = 0; i < rows; i++)
                    {
                        for (int j = 0; j < cols; j++)
                        {
                            boardString += board[i, j].ToString().PadLeft(3) + " ";
                        }
                        boardString += "\n";
                    }
                    //  Debug.Log(boardString);

                    cacheUsed = true;

                    rtpBoardCache[rtp].Add(finalBoard);
                    applyBoardToUI(board);
                    boardFound = true;
                    break;

                }

            }
            if (!cacheUsed)
            {
                if (rtpBoardCache.TryGetValue(rtp, out List<int[,]> cachedBoard) && cachedBoard.Count > 0)
                {
                    int[,] cachedboard = cachedBoard[Random.Range(0, cachedBoard.Count)];
                    applyBoardToUI(cachedboard);
                    FinalPayout = CheckWinningLines(cachedboard);
                    uiManager.mainWintext.text = FinalPayout.ToString("f2");
                    if (FinalPayout != 0)
                    {
                        if (!freeSpinInstance)
                        {
                            if (!isFreeSpin)
                            {
                                _SocketManager.sendPayout(FinalPayout);
                            }
                            else
                            {
                                _SocketManager.sendPayout(basePayout + correctFreeSPinpayout);
                            }
                        }
                    }
                    boardFound = true;
                }



            }
            if (!boardFound)
            {
                resultSummary.text = "No Combination found in 3000 tries (Combination may not be possible)";
                fillLinesIndex.Clear();
                noWinBoard();

            }
            else
            {
                resultSummary.text = summaryDetails;
            }

        }
        else
        {
            resultSummary.text = "";
            noWinBoard();
        }




    }

    void noWinBoard()
    {
        fillLinesIndex.Clear();
        int[,] board = new int[row, coloumn];
        int randomSeed = Random.Range(0, ImageRef.Count);

        for (int i = 0; i < row; i++)
        {
            board[i, 0] = randomSeed;
            randomSeed++;
            if (randomSeed >= ImageRef.Count)
            {
                randomSeed = 0;
            }
        }



        for (int i = 0; i < row; i++)
        {
            board[i, 1] = randomSeed;
            randomSeed += 2;
            if (randomSeed >= ImageRef.Count)
            {
                randomSeed = 0;
            }
        }

        if (isFreeSpin)
        {
            Debug.Log("isfreespin " + isFreeSpin);
            int scatterSymbols = Random.Range(3, 5);
            List<Vector2Int> placeholderPositions = new List<Vector2Int>();
            for (int col = 2; col < coloumn; col++)
            {
                for (int i = 0; i < row; i++)
                {
                    placeholderPositions.Add(new Vector2Int(i, col));
                    board[i, col] = Random.Range(0, ImageRef.Count);
                }
            }
            System.Random rng = new System.Random();
            placeholderPositions = placeholderPositions.OrderBy(x => rng.Next()).ToList();
            for (int i = 0; i < scatterSymbols && i < placeholderPositions.Count; i++)
            {
                Vector2Int pos = placeholderPositions[i];
                board[pos.x, pos.y] = scatterSymbol;
            }
        }
        else
        {
            for (int col = 2; col < coloumn; col++)
            {
                for (int i = 0; i < row; i++)
                {
                    board[i, col] = Random.Range(0, ImageRef.Count);
                }
            }
        }
        boardFound = true;
        applyBoardToUI(board);
    }


    void applyBoardToUI(int[,] board)
    {
        int imgIndex = placeHolder;
        int loosingImageSeed = 0;
        List<int> WinningNums = new List<int>();

        // Logging the board layout
        string boardString = "Board Layout:\n";

        for (int i = 0; i < row; i++)
        {
            for (int col = 0; col < coloumn; col++)
            {
                if (board[i, col] < placeHolder)
                {
                    imgIndex = board[i, col];
                    tempImages[i].images[col].sprite = ImageRef[imgIndex];
                    WinningNums.Add(imgIndex);
                }
                else
                {
                    if (board[i, col] == wildSymbol)
                    {
                        tempImages[i].images[col].sprite = wildIm;
                    }
                    else if (board[i, col] == scatterSymbol)
                    {
                        tempImages[i].images[col].sprite = scatterIm;
                    }

                }

                boardString += board[i, col].ToString() + "\t";
            }
            boardString += "\n";
        }

        // Debug.Log(boardString);
    }



    float CheckWinningLines(int[,] board)
    {
        currentLines.Clear();
        fillLinesIndex.Clear();
        lineSize.Clear();
        float totalPayout = 0;
        StringBuilder sb = new StringBuilder();
        for (int lineIndex = 0; lineIndex < Lines.Count; lineIndex++)
        {
            int[] line = Lines[lineIndex];
            int firstSymbol = board[line[0], 0];
            int matchCount = 1;


            for (int col = 1; col < coloumn; col++)
            {
                int row = line[col];
                int symbol = board[row, col];

                if ((symbol == firstSymbol || symbol == wildSymbol) && symbol != placeHolder)
                {

                    matchCount++;
                }
                else
                    break;
            }

            if (matchCount >= 3)
            {
                fillLinesIndex.Add(lineIndex);
                lineSize.Add(matchCount);
                float payout = 0;

                for (int i = 0; i < slotCalulationHelper.symbols.Count; i++)
                {
                    if (slotCalulationHelper.symbols[i].ImageIndex == firstSymbol && slotCalulationHelper.symbols[i].Combination == matchCount)
                    {
                        payout = slotCalulationHelper.symbols[i].Multiplier * currentBetPerLine;
                    }
                }

                totalPayout += payout;
                sb.Append("Line ").Append(lineIndex).Append(": x").Append(matchCount).Append(" ").Append(payout).Append(", ");
            }

        }
        summaryDetails = "Return to Player Rs: " + totalPayout.ToString("0.00") + "\n" + "\n" + "Multipliers: " + sb.ToString();
        return totalPayout;

    }

    void randomFillReelsImages()
    {
        for (int i = 0; i < tempImages.Count; i++)
        {
            for (int j = 0; j < tempImages[i].images.Count; j++)
            {
                int m = Random.Range(0, ImageRef.Count);
                tempImages[i].images[j].sprite = ImageRef[m];
            }
        }
    }

    void stopAllAnimation()
    {
        for (int i = 0; i < tempImages.Count; i++)
        {
            for (int j = 0; j < tempImages[i].images.Count; j++)
            {

                tempImages[i].symbolAnim[j].stopAnimation();
            }
        }
    }

    void quitApplication()
    {
        Application.Quit();
    }

    [System.Serializable]
    public class ImageGroup
    {
        public List<Image> images = new List<Image>();
        public List<SymbolAnimation> symbolAnim = new List<SymbolAnimation>();
    }

    [System.Serializable]
    public struct lineData
    {
        public int lineIndex;
        public int symbol;
        public int comination;
        public int multiplier;
        public int[] linePositions;
    }
    
    

}
