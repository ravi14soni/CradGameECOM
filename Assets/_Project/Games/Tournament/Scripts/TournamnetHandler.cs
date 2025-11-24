using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using TMPro;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

[System.Serializable]
public class Tournament
{
    public int id;
    public string registration_start_date;
    public string registration_start_time;
    public string start_date;
    public string start_time;
    public int registration_fee;
    public int winning_amount;
    public string name;
    public int max_player;
    public int total_round;
    public object is_mega_tournament;  // Can be null, so use 'object' or 'Nullable'
    public int is_completed;
    public int participationStatus;
    public int total_participants;
    public int is_full;
    public int can_register;
    public int tournament_status;
    public int upcoming_round_time;
    public string upcoming_round;
    public int current_round;

    public string registration_start_time_format;
    public string registration_start_date_format;
    public string start_date_format;
    public string start_time_format;

    public string start_time_in_second;

}

[System.Serializable]
public class TournamentListResponse
{
    public string message;
    public List<Tournament> tournaments;
    public int code;
}


public class TournamnetHandler : MonoBehaviour
{
    public TournamentListResponse tournament;
    public TurnamentList TurnamentPopup;
    public Transform ContectTurnament;

    public List<Tournament> tournaments;
    public GameObject InfoPenal;

    public TurnamateInfoReference turnamateInfoReference;

    public static TournamnetHandler instance;

    private List<TurnamentList> m_LocalList = new List<TurnamentList>();

    [Header("Info Reference")]
    public Button Round_Button, Prize_Button;
    public GameObject Round_Penal, Prize_Penal;
    public Sprite RoundOff, RoundOn, PrizeOff, PrizeOn;

    [Header("Prize Reference")]

    public Transform PrizeContent;
    public Transform GameRoundContent;
    public GameObject m_PrizePrefab;
    public GameObject m_GameRoundPrefab;
    public Transform wincontent;
    public GameObject prize;



    void Awake()
    {
        instance = this;
        GetTurnamentsList();
        Round_Button.onClick.AddListener(ToggleRoundSelection);
        Prize_Button.onClick.AddListener(TogglePrizeSelection);
    }
    private void TogglePrizeSelection()
    {
        SetButtonState(false); // Prize mode
    }

    private void ToggleRoundSelection()
    {
        SetButtonState(true); // Round mode
    }
    private void SetButtonState(bool isRoundMode)
    {
        if (isRoundMode)
        {
            Round_Button.image.sprite = RoundOn;
            Prize_Button.image.sprite = PrizeOff;
            Round_Penal.SetActive(true);
            Prize_Penal.SetActive(false);
        }
        else
        {
            Round_Button.image.sprite = RoundOff;
            Prize_Button.image.sprite = PrizeOn;
            Round_Penal.SetActive(false);
            Prize_Penal.SetActive(true);
        }
    }

    public void GetTurnamentsList()
    {
        StartCoroutine(TournamentList());
    }
    public IEnumerator TournamentList()
    {
        string Url = Configuration.RummyTournamentList;
        Debug.Log("RES_Check + API-Call + RummyTournamentList" + Configuration.GetToken());
        WWWForm form = new WWWForm();
        form.AddField("user_id", Configuration.GetId());
        form.AddField("token", Configuration.GetToken());
        form.AddField("tournament_type_id", PlayerPrefs.GetString("tournament_type_id"));
        UnityWebRequest www = UnityWebRequest.Post(Url, form);
        www.SetRequestHeader("Token", Configuration.TokenLoginHeader);

        yield return www.SendWebRequest();
        if (www.result == UnityWebRequest.Result.Success)
        {
            var responseText = www.downloadHandler.text;
            Debug.Log("Res_Value + Tournament list Response: " + responseText);

            tournament = new TournamentListResponse();
            tournament = JsonUtility.FromJson<TournamentListResponse>(responseText);

            for (int i = 0; i < m_LocalList.Count; i++)
            {
                DestroyImmediate(m_LocalList[i].gameObject);
            }
            m_LocalList.Clear();

            for (int i = 0; i < tournament.tournaments.Count; i++)
            {
                if (tournament.tournaments[i].is_completed != 1)
                {
                    TurnamentList Tournament = Instantiate(TurnamentPopup, ContectTurnament);
                    var Data = tournament.tournaments[i];
                    m_LocalList.Add(Tournament);
                    Tournament.SetData(Data);
                }
                else
                {
                    TurnamentList Tournament = Instantiate(TurnamentPopup, ContectTurnament);
                    var Data = tournament.tournaments[i];
                    m_LocalList.Add(Tournament);
                    Tournament.iscompleted = true;
                    Tournament.wincontent = wincontent;
                    Tournament.winpanel = prize;
                    Tournament.SetData(Data);
                }
            }
        }
        else
        {
            Debug.Log(www.error);
        }
        yield return null;
    }
    List<GameObject> m_gameContentPrefab = new List<GameObject>();
    public void SetInfoData(TournamentInfo Info)
    {

        m_gameContentPrefab.ForEach(x => DestroyImmediate(x));
        m_gameContentPrefab.Clear();

        for (int i = 0; i < Info.rounds.Count; i++)
        {
            var mDataobject = Instantiate(m_GameRoundPrefab, GameRoundContent);
            mDataobject.transform.GetChild(0).GetComponent<Text>().text = +Info.rounds[i].round + " Positions";
            mDataobject.transform.GetChild(1).GetComponent<Text>().text = Info.rounds[i].start_time.ToString();
            m_gameContentPrefab.Add(mDataobject);
        }
        for (int i = 0; i < Info.prizes.Count; i++)
        {
            var mDataobject = Instantiate(m_PrizePrefab, PrizeContent);

            var prize = Info.prizes[i];
            mDataobject.transform.GetChild(0).GetComponent<Text>().text = prize.to_position != 1
            ? $"{prize.from_position}-{prize.to_position} Positions"
            : $"{prize.from_position} Position";
            mDataobject.transform.GetChild(1).GetComponent<Text>().text = "<color=#363332>₹ " + prize.winning_price + "</color>";
            mDataobject.transform.GetChild(2).GetComponent<Text>().text = prize.players;
            m_gameContentPrefab.Add(mDataobject);
        }

        InfoPenal.SetActive(true);
        turnamateInfoReference.SetText(Info);
    }

    public void OnCloseTournamtes()
    {
        GetComponent<GameSelection>().loaddynamicscenebyname("HomePage.unity");
    }
    public void OpenGameplay()
    {
        this.GetComponent<GameSelection>().loaddynamicscenebyname("Tournament_Rummy.unity");
    }
}
[System.Serializable]
public class TurnamateInfoReference
{
    public Text StartTime;
    public Text StartDate;
    public Text RegistrationFee;
    public Text WinAmout;
    public Text MaximumPlayer;
    public Text Totalparticipants;

    public void SetText(TournamentInfo tournament)
    {
        // StartTime.text = tournament.start_time;
        // Totalparticipants.text = tournament.total_participants.ToString();
        DateTime parsedDate = DateTime.ParseExact(tournament.start_date, "yyyy-MM-dd", CultureInfo.InvariantCulture);
        StartDate.text = parsedDate.ToString("dd-MM-yyyy");
        RegistrationFee.text = "₹ " + tournament.registration_fee.ToString();
        WinAmout.text = "₹ " + tournament.winning_amount;
        MaximumPlayer.text = tournament.max_player.ToString();
    }


}
