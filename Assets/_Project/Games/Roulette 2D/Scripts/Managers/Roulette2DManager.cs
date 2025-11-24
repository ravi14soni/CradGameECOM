using System;
using System.Collections;
using System.Collections.Generic;
using Best.SocketIO;
using Best.SocketIO.Events;
using DG.Tweening;
using EasyUI.Toast;
using Newtonsoft.Json;
using TMPro;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

[Serializable]
public class RoulettePutBetResponse
{
    public string message;
    public string wallet;
    public int code;
}

public class Roulette2DManager : MonoBehaviour
{
    public string custom_namespace = "/roulette";
    public RouletteRootObject RouletteData;
    public bool history_shown = false;

    [Header("Controller Details")]
    private SocketManager Manager;

    [Header("Wallet Text")]
    public TextMeshProUGUI UserWalletText;

    [Header("Timer Objs")]
    public Text timertext;

    [Header("History objs")]
    public List<string> lastwinningprediction;
    public List<TextMeshProUGUI> lastwinningpredictiontext;

    [Header("Game play related variables")]
    public bool can_bet;
    public int bet_amount;
    public List<string> amount_placed;
    public List<Transform> amount_button;
    public List<GameObject> coin_prefab;
    public GameObject newCoinPrefab;
    public List<GameObject> instantiated_coins;
    public Sprite selectedCoinSprite;
    public Text stoptext;
    public GameObject stop;
    bool show;
    public RotateRoulette wheel;

    [Header("highlight")]
    public List<GameObject> twelve_win;
    public List<GameObject> half_win;
    public List<GameObject> even_odd_win;
    public List<GameObject> win;
    public List<GameObject> red_black;

    [Header("Coins Buttons")]
    public List<GameObject> coin_button;
    public GameObject selected_coin;
    public int coin_to_instantiate;
    public TextMeshProUGUI total_text;
    public TextMeshProUGUI winningText;
    public int total_Bet;

    public Animator mainBoardAnim;
    public Image timerImage;
    public bool isTimerAnim;
    public bool isZoom;
    public bool isWheelRolling;

    public bool isStopBet;

    public static Roulette2DManager instance;

    public List<GameObject> allCoinRings;

    void Awake()
    {
        if (instance == null)
            instance = this;
        SelectCoin(coin_button[0]);
        foreach (var btn in coin_button)
            btn.GetComponent<Button>().interactable = false;
        //UserWalletText.text = FormatNumber(Configuration.GetWallet());
        UserWalletText.text = Configuration.GetWallet();
        var url = Configuration.BaseSocketUrl;
        Manager = new SocketManager(new Uri(url));
        var customNamespace = Manager.GetSocket(custom_namespace);
        customNamespace.On<ConnectResponse>(SocketIOEventTypes.Connect, OnConnected);
        Manager.Open();
        customNamespace.On(SocketIOEventTypes.Disconnect, OnDisconnected);
        customNamespace.On<string>("roulette_timer", Onroulette_TimerResponse);
        customNamespace.On<string>("roulette_status", OnrouletteStatus_statusResponse);
        history_shown = false;
    }

    #region Socket Connection/DisConnection
    private void OnConnected(ConnectResponse resp)
    {
        Debug.Log("RES_Check + Connect : " + resp.sid);
        // Debug.Log("RES_Check + timer event call");
        // splitsbet.SetActive(true);
        // GetTimer();
    }

    public void OnDisconnected()
    {
        Manager.Close();
    }

    #endregion

    #region Cancel Bet

    public void Cancel_Bet()
    {
        if (RouletteData.game_data[0].status == "0")
        {
            StartCoroutine(CancelBet());
        }
        else
        {
            //showtoastmessage("Game not started");
        }
    }

    IEnumerator CancelBet()
    {
        string url = Configuration.RouletteCancelBet;
        WWWForm form = new WWWForm();

        form.AddField("user_id", Configuration.GetId());
        form.AddField("token", Configuration.GetToken());
        form.AddField("game_id", RouletteData.game_data[0].id);
        Debug.Log("RES_Check + id: " + Configuration.GetId());
        Debug.Log("RES_Check + Token: " + Configuration.GetToken());
        Debug.Log("RES_Check + game_data_id: " + RouletteData.game_data[0].id);

        using (UnityWebRequest request = UnityWebRequest.Post(url, form))
        {
            request.SetRequestHeader("Token", Configuration.TokenLoginHeader);

            yield return request.SendWebRequest();

            if (
                request.result == UnityWebRequest.Result.ConnectionError
                || request.result == UnityWebRequest.Result.ProtocolError
            )
            {
                Debug.LogError("Error: " + request.error);
            }
            else
            {
                RoulettePutBetResponse betresp = JsonUtility.FromJson<RoulettePutBetResponse>(
                    request.downloadHandler.text
                );
                if (betresp.code == 200)
                {
                    Debug.Log("RES_Check + Cancel + " + request.downloadHandler.text);
                    //showtoastmessage(betresp.message);
                    string walletString = betresp.wallet;
                    //string walletString = Configuration.GetWallet();
                    if (double.TryParse(walletString, out double userCoins))
                    {
                        PlayerPrefs.SetString("wallet", userCoins.ToString("F2"));
                        PlayerPrefs.Save();
                        UserWalletText.text = FormatNumber(Configuration.GetWallet());
                    }
                    // total_bet = 0;
                    // total_text.text = "Total: " + total_bet;
                    // // foreach (BetSpace bet in BetPool.Instance._BetsList)
                    // //     bet.Clear();
                    ClearCoins();
                    //BetPool.Instance.Clear();
                }
                else
                {
                    //showtoastmessage("No bet to cancel");
                }
            }
        }
    }

    #endregion

    #region Timer Functions

    private void Onroulette_TimerResponse(string args)
    {
        Debug.Log("RES_Value + Timer :" + args);
        if (!show)
            StartCoroutine(Showplacebet());

        //NewAudioManager.instance.PlayOneShort(NewAudioManager.instance.clockSound);
        timertext.text = "0 : " + args;
        can_bet = true;

        int timeLeft = int.Parse(args);

        if (timeLeft <= 15 && !isTimerAnim)
        {
            StartCoroutine(nameof(TimerImageAnim));
        }

        if (timeLeft <= 9)
        {
            isTimerAnim = false;
            timerImage.enabled = false;
        }

        if (timeLeft <= 10)
            ChangeAnimationAsNormale();
        else
            isStopBet = false;
    }

    IEnumerator TimerImageAnim()
    {
        isTimerAnim = true;
        while (isTimerAnim) // Loop for the animation effect
        {
            timerImage.enabled = true;
            yield return new WaitForSeconds(0.5f);
            timerImage.enabled = false;
            yield return new WaitForSeconds(0.5f);
        }
    }

    IEnumerator Showplacebet()
    {
        ;
        foreach (var btn in coin_button)
            btn.GetComponent<Button>().interactable = true;
        show = true;
        //UpdateButtonInteractability(Configuration.GetWallet());
        //putbetanim.SetActive(true);
        yield return new WaitForSeconds(2);
        //putbetanim.SetActive(false);
    }
    #endregion

    #region Status Function

    private void OnrouletteStatus_statusResponse(string args)
    {
        Debug.Log("RES_Value + Roulette Status JSON: " + args);
        RouletteData = JsonUtility.FromJson<RouletteRootObject>(args);
        if (!history_shown)
        {
            ShowHistoryPrediction();
            history_shown = true;
        }
        CheckForGameOver();
    }

    #endregion

    #region Winning History

    private List<string> blackNumberList = new List<string>
    {
        "2",
        "4",
        "6",
        "8",
        "10",
        "11",
        "13",
        "15",
        "17",
        "20",
        "22",
        "24",
        "26",
        "28",
        "29",
        "31",
        "33",
        "35",
    };

    private List<string> redNumberList = new List<string>
    {
        "1",
        "3",
        "5",
        "7",
        "9",
        "12",
        "14",
        "16",
        "18",
        "21",
        "19",
        "23",
        "25",
        "27",
        "30",
        "32",
        "34",
        "36",
    };

    private List<string> greenNumberList = new List<string> { "0", "00" };

    public void ShowHistoryPrediction()
    {
        lastwinningprediction.Clear();

        // Populate lastwinningprediction from RouletteData
        for (int i = 0; i < RouletteData.last_winning.Count; i++)
        {
            lastwinningprediction.Add(RouletteData.last_winning[i].winning);
        }

        // Update UI and log with color
        for (int i = 0; i < lastwinningpredictiontext.Count; i++)
        {
            if (RouletteData.last_winning.Count > i)
            {
                string text = lastwinningprediction[i];
                lastwinningpredictiontext[i].text = text;
                LogWithColor(lastwinningpredictiontext[i], text);
            }
        }

        wheel.ball.SetBallPosition(lastwinningpredictiontext[0].text);
    }

    void LogWithColor(TextMeshProUGUI textMesh, string text)
    {
        if (ContainsFromList(text, blackNumberList))
        {
            Debug.Log("<color=white>" + text + "</color>");
            textMesh.color = Color.white;
        }
        else if (ContainsFromList(text, redNumberList))
        {
            Debug.Log("<color=red>" + text + "</color>");
            textMesh.color = Color.red;
        }
        else if (ContainsFromList(text, greenNumberList))
        {
            Debug.Log("<color=green>" + text + "</color>");
            textMesh.color = Color.green;
        }
        else
        {
            Debug.Log(text); // Default log if it doesn't match any list
        }
    }

    bool ContainsFromList(string text, List<string> list)
    {
        return list.Contains(text); // Direct match instead of substring search
    }
    #endregion

    #region place bet

    public void ChangeAnimationAsNormale()
    {
        isStopBet = true;
        if (isZoom)
        {
            isZoom = false;
            mainBoardAnim.enabled = true;
            mainBoardAnim.Play("mainPlayingBoardReverce");
            //mainBoardAnim.SetFloat("Speed", -1f);
            Invoke(nameof(DisableAnimator), 1f);
        }
    }

    void DisableAnimator() => mainBoardAnim.enabled = false;

    public void PlceBet(string bet)
    {
        if (isStopBet)
            return;
        if (isWheelRolling)
            return;
        if (!isZoom)
        {
            isZoom = true;
            mainBoardAnim.enabled = true;
            mainBoardAnim.Play("mainPlayingBoard");
            //mainBoardAnim.SetFloat("Speed", 1f);
        }

        StartCoroutine(PutBet(bet));
    }

    IEnumerator PutBet(string bet)
    {
        if (can_bet)
        {
            /*string url = Configuration.BaseUrl + "api/Roulette/place_bet";*/
            string url = Configuration.RoulettePlaceBet;
            WWWForm form = new WWWForm();

            form.AddField("user_id", Configuration.GetId());
            form.AddField("token", Configuration.GetToken());
            form.AddField("game_id", RouletteData.game_data[0].id);
            form.AddField("bet", bet);
            form.AddField("amount", bet_amount);
            Debug.Log("RES_Check + id: " + Configuration.GetId());
            Debug.Log("RES_Check + bet: " + bet);
            Debug.Log("RES_Check + Token: " + Configuration.GetToken());
            Debug.Log("RES_Check + game_data_id: " + RouletteData.game_data[0].id);

            using (UnityWebRequest request = UnityWebRequest.Post(url, form))
            {
                request.SetRequestHeader("Token", Configuration.TokenLoginHeader);

                yield return request.SendWebRequest();

                if (
                    request.result == UnityWebRequest.Result.ConnectionError
                    || request.result == UnityWebRequest.Result.ProtocolError
                )
                {
                    Debug.LogError("Error: " + request.error);
                }
                else
                {
                    RoulettePutBetResponse bet_resp = JsonUtility.FromJson<RoulettePutBetResponse>(
                        request.downloadHandler.text
                    );
                    Debug.Log("RES_Check + betresp + " + request.downloadHandler.text);
                    if (bet_resp.code == 200)
                    {
                        total_Bet += bet_amount;
                        total_text.text = "" + total_Bet;
                        //NewAudioManager.instance.PlayClip(NewAudioManager.instance.coinsoundclip);
                        amount_placed[int.Parse(bet)] = amount_placed[int.Parse(bet)] + bet_amount;
                        // GameObject instance = Instantiate(
                        //     coin_prefab[coin_to_instantiate].gameObject,
                        //     selected_coin.transform.position,
                        //     Quaternion.identity
                        // );


                        GameObject instance = Instantiate(
                            newCoinPrefab.gameObject,
                            selected_coin.transform.position,
                            Quaternion.identity
                        );

                        string walletString = bet_resp.wallet;
                        if (double.TryParse(walletString, out double userCoins))
                        {
                            PlayerPrefs.SetString("wallet", userCoins.ToString("F2"));
                            PlayerPrefs.Save();
                            //UserWalletText.text = FormatNumber(Configuration.GetWallet());
                            UserWalletText.text = Configuration.GetWallet();
                        }

                        instantiated_coins.Add(instance);

                        // Set parent to selected_coin
                        instance.transform.SetParent(selected_coin.transform);

                        // Remove the SpriteRenderer and add a UI.Image
                        SpriteRenderer spriteRenderer = instance.GetComponent<SpriteRenderer>();
                        if (spriteRenderer != null)
                        {
                            Destroy(spriteRenderer); // Remove SpriteRenderer
                        }

                        Text text = instance.transform.GetChild(0).GetComponent<Text>();
                        text.text = bet_amount.ToString("");

                        // Add the UI.Image component to the instance
                        //Image image = instance.AddComponent<Image>();

                        // Set the sprite for the Image component
                        // image.sprite = coin_prefab[coin_to_instantiate]
                        //     .GetComponent<SpriteRenderer>()
                        //     .sprite;

                        // Set the RectTransform for positioning (since it's now UI)
                        RectTransform rectTransform = instance.GetComponent<RectTransform>();
                        rectTransform.sizeDelta = new Vector2(100, 100); // Adjust size if needed
                        rectTransform.anchoredPosition = Vector2.zero; // Position the image in the parent

                        instance.transform.localScale = new Vector3(0.5f, 0.5f, 0.5f);

                        instance.transform.SetParent(amount_button[int.Parse(bet)]);
                        rectTransform.anchoredPosition = Vector2.zero;
                        //instance.transform.DOScale(0.48f, 0.3f);

                        // Animate the movement and scaling
                        // instance
                        //     .transform.DOMove(amount_button[int.Parse(bet)].position, 0.5f)
                        //     .OnComplete(() =>
                        //     {
                        //         // After move, change the parent to the target and scale the object
                        //         instance.transform.SetParent(amount_button[int.Parse(bet)]);
                        //         rectTransform.anchoredPosition = Vector2.zero;
                        //         instance.transform.DOScale(0.48f, 0.3f); // Scale to 0.95 in 0.3 seconds
                        //     });
                    }
                    else
                    {
                        //showtoastmessage(bet_resp.message);
                    }
                }
            }
        }
    }

    public void showtoastmessage(string message)
    {
        //StartCoroutine(showtoastimage(message));
        Toast.Show(message, 3f);
    }

    #endregion

    #region Select Coins

    public void SelectCoin(GameObject selected)
    {
        foreach (GameObject green in allCoinRings)
        {
            green.SetActive(false);
        }
        selected.transform.GetChild(0).gameObject.SetActive(true);
        selected_coin = selected;

        //NewAudioManager.instance.PlayOneShort(NewAudioManager.instance.coinSelect);
        for (int i = 0; i < coin_button.Count; i++)
        {
            //coin_to_instantiate = i;
            if (coin_button[i] == selected_coin)
            {
                //coin_button[i].transform.localScale = new Vector3(1.2f, 1.2f, 1.2f);
                coin_to_instantiate = i;
            }
            //else
            //coin_button[i].transform.localScale = new Vector3(1f, 1f, 1f);
        }

        bet_amount = int.Parse(selected_coin.name);
    }

    #endregion

    #region Winning Condition

    public void CheckForGameOver()
    {
        if (RouletteData.game_data[0].status == "1")
        {
            foreach (var btn in coin_button)
                btn.GetComponent<Button>().interactable = false;
            timertext.text = "0 : 0";
            StartCoroutine(ShowWinner());
            Debug.Log("RES_Check + Game Ended");
            Debug.Log("RES_Value + Game Status 1");
        }
    }

    public IEnumerator ShowWinner()
    {
        yield return new WaitForSeconds(0.5f);
        wheel.enabled = true;
        yield return new WaitForSeconds(9);
        ShowHistoryPrediction();
        //StartCoroutine(HighlighWinner(Get12Range(int.Parse(RouletteData.game_data[0].winning))));
        //StartCoroutine(HighlighWinner(GethalfRange(int.Parse(RouletteData.game_data[0].winning))));
        //StartCoroutine(HighlighWinner(GetevenRange(int.Parse(RouletteData.game_data[0].winning))));
        //StartCoroutine(HighlighWinner(GetRedRange(int.Parse(RouletteData.game_data[0].winning))));
        StartCoroutine(HighlighWinner(GetNumRange(int.Parse(RouletteData.game_data[0].winning))));
        StartCoroutine(ReStart());
    }

    public IEnumerator HighlighWinner(GameObject obj)
    {
        for (int i = 0; i < 5; i++)
        {
            // Toggle the object (enable it)
            obj.SetActive(true);
            yield return new WaitForSeconds(0.5f);

            // Toggle the object (disable it)
            obj.SetActive(false);
            yield return new WaitForSeconds(0.5f);
        }
    }

    GameObject Get12Range(int num)
    {
        // Using integer division to calculate the range
        int range = num / 12;

        switch (range)
        {
            case 0:
                return twelve_win[0]; // First 12
            case 1:
                return twelve_win[1]; // Second 12
            case 2:
                return twelve_win[2]; // Third 12
            default:
                return null; // Out of range
        }
    }

    GameObject GethalfRange(int num)
    {
        if (num < 19)
            return half_win[0];
        else
            return half_win[1];
    }

    GameObject GetevenRange(int num)
    {
        // Using integer division to calculate the range
        bool isEven = num % 2 == 0;

        if (isEven)
            return even_odd_win[0];
        else
            return even_odd_win[1];
    }

    GameObject GetRedRange(int num)
    {
        foreach (var obj in amount_button)
        {
            if (int.Parse(obj.name) == num)
            {
                if (obj.GetComponent<Color_Holder>().color == "red")
                {
                    return red_black[0];
                }
                else if (obj.GetComponent<Color_Holder>().color == "black")
                {
                    return red_black[1];
                }
            }
        }
        return null;
    }

    GameObject GetNumRange(int num)
    {
        foreach (var obj in win)
        {
            if (int.Parse(obj.name) == num)
            {
                return obj;
            }
        }
        return null;
    }

    public IEnumerator ReStart()
    {
        show = false;
        isZoom = false;
        yield return new WaitForSeconds(1.5f);
        StartCoroutine(GetResult());
        yield return new WaitForSeconds(1);
        ClearCoins();
    }

    public void ClearCoins()
    {
        foreach (var coin in instantiated_coins)
            Destroy(coin);

        instantiated_coins.Clear();

        total_Bet = 0;
        total_text.text = "" + total_Bet;
    }

    #endregion

    #region Fetch Result

    public IEnumerator GetResult()
    {
        Debug.Log("Login");
        string Url = Configuration.rouletteresult;
        Debug.Log("RES_Check + API-Call + Roluette Result");
        WWWForm form = new WWWForm();
        form.AddField("user_id", Configuration.GetId());
        form.AddField("token", Configuration.GetToken());
        form.AddField("game_id", RouletteData.game_data[0].id);
        UnityWebRequest www = UnityWebRequest.Post(Url, form);
        www.SetRequestHeader("Token", Configuration.TokenLoginHeader);

        yield return www.SendWebRequest();
        if (www.result == UnityWebRequest.Result.Success)
        {
            var responseText = www.downloadHandler.text;
            Debug.Log("Res_Value + Result: " + responseText);
            RouletteBetResult rouletteResult = new RouletteBetResult();
            rouletteResult = JsonConvert.DeserializeObject<RouletteBetResult>(responseText);
            if (rouletteResult.code == 101)
            {
                yield return null;
            }
            else if (rouletteResult.code == 102)
            {
                //NewAudioManager.instance.PlayWin();
                //showtoastmessage("congratulation!! You Won " + rouletteResult.win_amount);
                winningText.text = rouletteResult.win_amount.ToString();
                //NewAudioManager.instance.PlayRoulleteClip(NewAudioManager.instance.roulleteWin);
            }
            else if (rouletteResult.code == 103)
            {
                if (rouletteResult.win_amount > 0)
                {
                    //NewAudioManager.instance.PlayRoulleteClip(NewAudioManager.instance.roulleteWin);
                    //showtoastmessage("congratulation!! You Won " + rouletteResult.win_amount);
                    winningText.text = rouletteResult.win_amount.ToString();
                }
                else
                {
                    //NewAudioManager.instance.PlayRoulleteClip(
                        //NewAudioManager.instance.roulleteLoss
                    //);
                    //showtoastmessage(
                    //"Better Luck Next Time, You Lost " + rouletteResult.diff_amount
                    //);
                    winningText.text = "0";
                }
            }
            Invoke(nameof(ResetWinningText), 3f);
        }
    }

    void ResetWinningText() => winningText.text = "0";

    #endregion

    #region wallet related functions

    string FormatNumber(string number)
    {
        if (float.Parse(number) >= 1000 && float.Parse(number) < 10000)
        {
            return (float.Parse(number) / 1000f).ToString("0.0") + "k";
        }
        else if (float.Parse(number) >= 10000)
        {
            return (float.Parse(number) / 1000).ToString("0.#") + "k";
        }
        else
        {
            return number.ToString();
        }
    }

    #endregion

    #region  exit

    public void ExitGame()
    {
        Manager.Close();
        this.transform.GetComponent<GameSelection>().loaddynamicscenebyname("HomePage.unity");
    }

    #endregion
}
