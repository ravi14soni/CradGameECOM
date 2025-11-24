using System;
using System.Collections;
using System.Collections.Generic;
using EasyUI.Toast;
using Newtonsoft.Json;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Networking;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

[System.Serializable]
public class Winner
{
    public int tournament_id;
    public float amount;
    public int user_id;
    public int total_points;
    public int round;
    public int position;
    public int is_ticket_win;
    public string user_name;
    public string profile_pic;
}

[System.Serializable]
public class winResponse
{
    public string message;
    public List<Winner> winners;
    public int code;
}

public class TurnamentList : MonoBehaviour
{
    public TextMeshProUGUI m_name;
    public Text m_winning_amount;
    public Text m_registration_fee;
    public Text m_start_time;
    public Text m_start_date;
    public Text m_RegistrationDetail;

    public Text m_MaxPlayer;

    public Text m_TimeText;

    public int m_id;
    public Button m_JoinButton;
    public Button m_InfoButton;

    public Sprite GreenSprite;
    public Sprite BlackWhite;

    public Tournament m_tournament;
    public TournamentParticipateResponse TournamentParticipateResponse;

    private Text m_ButtonText;
    public GameObject winprefab;
    public Transform wincontent;
    public bool iscompleted;
    public GameObject winpanel;

    public Tournament_Info tournament_Info;
    public void SetData(Tournament tournament)
    {
        m_tournament = tournament;
        m_name.text = tournament.name;
        m_registration_fee.text = "₹ " + tournament.registration_fee.ToString();
        m_winning_amount.text = "₹ " + tournament.winning_amount.ToString();
        m_id = tournament.id;
        Debug.Log("RES_Check + upcoming_round " + tournament.upcoming_round);
        if (tournament.upcoming_round == null)
        {
            Debug.Log("RES_check + Tournament reg start");
            m_RegistrationDetail.text = "Registration Starts at <color=#ffffffff>" + tournament.registration_start_time_format + "</color> " + tournament.registration_start_date_format;
        }
        else
        {
            Debug.Log("RES_check + Tournament next round start");
            StartNextRoundCountdown(tournament.upcoming_round_time, tournament.upcoming_round.ToString());
        }
        m_start_time.text = tournament.start_time_format + " " + tournament.start_date_format;
        m_MaxPlayer.text = tournament.total_participants + " / " + tournament.max_player.ToString();
        m_JoinButton.onClick.AddListener(JoinNowButton);
        m_InfoButton.onClick.AddListener(OpenInfoButton);
        m_ButtonText = m_JoinButton.GetComponentInChildren<Text>();

        if (tournament.start_time_in_second != "")
        {
            StartCountdown(int.Parse(tournament.start_time_in_second));
        }
        else
        {
            m_TimeText.text = "";
        }

        // if (tournament.can_register == 0)
        // {
        //     m_JoinButton.interactable = false;
        // }
        // else
        // {
        //     m_JoinButton.interactable = true;
        // }
        if (tournament.tournament_status == 0)
        {
            m_ButtonText.text = "Join";
            m_JoinButton.interactable = true;
        }
        else if (tournament.tournament_status == 1)
        {
            Debug.Log("Set Already joined");
            m_ButtonText.text = "Joined";
            m_JoinButton.interactable = false;
        }
        else if (tournament.tournament_status == 2 || tournament.tournament_status == 4)
        {
            Debug.Log("Set take Seat");
            m_JoinButton.onClick.RemoveAllListeners();

            // Set Take Button Green And Text 
            m_JoinButton.image.sprite = GreenSprite;
            m_ButtonText.text = "Take Seat";
            m_JoinButton.interactable = true;
            m_JoinButton.onClick.AddListener(TakeSeat);
        }
        else if (tournament.tournament_status == 5)
        {
            m_ButtonText.text = "<color=#504a49>Expired</color>";
            m_JoinButton.image.sprite = BlackWhite;
            m_JoinButton.interactable = false;
        }

        if (iscompleted == true)
        {
            checkprizes();
        }
    }
    private void OpenInfoButton()
    {
        StartCoroutine(TournamentInfo());
    }
    private void TakeSeat()
    {
        PlayerPrefs.SetString("m_id", m_id.ToString());
        PlayerPrefs.SetString("PlayFromTournaments", "PlayFromTournaments");
        TournamnetHandler.instance.OpenGameplay();
        //this.GetComponent<GameSelection>().loaddynamicscenebyname("Tournament_Rummy.unity");
        //SceneManager.LoadScene("Tournament_Rummy");
    }
    private void JoinNowButton()
    {
        Debug.Log("Joine Table ID:" + m_id);
        StartCoroutine(TournamentParticipate());
    }
    public IEnumerator TournamentParticipate()
    {
        Debug.Log("TournamentParticipate::" + Configuration.GetToken() + "::" + Configuration.GetId());
        string Url = Configuration.RummyTournamentParticipate;
        WWWForm form = new WWWForm();
        form.AddField("user_id", Configuration.GetId());
        form.AddField("token", Configuration.GetToken());
        form.AddField("tournament_id", m_id);
        UnityWebRequest www = UnityWebRequest.Post(Url, form);
        www.SetRequestHeader("Token", Configuration.TokenLoginHeader);

        yield return www.SendWebRequest();
        if (www.result == UnityWebRequest.Result.Success)
        {
            var responseText = www.downloadHandler.text;
            Debug.Log("Res_Check TournamentParticipate" + Url);
            Debug.Log("Res_Value  TournamentParticipate Response: " + responseText);

            TournamentParticipateResponse = new TournamentParticipateResponse();
            TournamentParticipateResponse = JsonUtility.FromJson<TournamentParticipateResponse>(responseText);
            if (TournamentParticipateResponse.code == 200)
            {
                Debug.Log("You are Joined this Tournament");
                m_ButtonText.text = "Joined";
                TournamnetHandler.instance.GetTurnamentsList();
                m_JoinButton.interactable = false;
            }
            else
            {
                showtoastmessage(TournamentParticipateResponse.message);
            }
        }
    }


    public void showtoastmessage(string message)
    {
        Toast.Show(message, 3f);
    }

    public IEnumerator TournamentInfo()
    {
        Debug.Log("TournamentInfo Click Call API");
        string Url = Configuration.RummyTournamentInfo;
        WWWForm form = new WWWForm();
        form.AddField("tournament_id", m_id);
        UnityWebRequest www = UnityWebRequest.Post(Url, form);
        www.SetRequestHeader("Token", Configuration.TokenLoginHeader);

        yield return www.SendWebRequest();
        if (www.result == UnityWebRequest.Result.Success)
        {
            var responseText = www.downloadHandler.text;
            Debug.Log("Tournament Info Response: " + responseText);
            tournament_Info = new Tournament_Info();
            tournament_Info = JsonUtility.FromJson<Tournament_Info>(responseText);
            TournamnetHandler.instance.SetInfoData(tournament_Info.tournament);
        }
    }

    public int countdownSeconds = 10;      // Set the countdown duration in seconds
    private float remainingTime;
    private bool isCountingDown = false;
    public void StartCountdown(int seconds)
    {
        remainingTime = seconds;
        if (!isCountingDown)
        {
            StartCoroutine(CountdownCoroutine());
        }
    }
    private IEnumerator CountdownCoroutine()
    {
        isCountingDown = true;

        while (remainingTime > 0)
        {
            m_TimeText.text = "Start In: " + FormatTime(remainingTime);
            yield return new WaitForSeconds(1f); // Wait for 1 second
            remainingTime--;
            if (remainingTime == 300)
            {
                TournamnetHandler.instance.GetTurnamentsList();
                m_TimeText.text = "Take Call";
            }
        }

        // Ensure the final text shows 00:00 when the countdown reaches zero
        m_TimeText.text = "Start In: " + "00:00";

        isCountingDown = false;
        Debug.Log("Countdown complete!");


    }

    public void StartNextRoundCountdown(int seconds, string round)
    {
        remainingTime = seconds;
        if (!isCountingDown)
        {
            StartCoroutine(NextRoundCountdownCoroutine(round));
        }
    }

    private IEnumerator NextRoundCountdownCoroutine(string round)
    {
        isCountingDown = true;

        while (remainingTime > 0)
        {
            m_RegistrationDetail.text = "Round " + round + " Start In : " + FormatTime(remainingTime);
            yield return new WaitForSeconds(1f); // Wait for 1 second
            remainingTime--;
        }

        // Ensure the final text shows 00:00 when the countdown reaches zero
        m_RegistrationDetail.text = "Start In: " + "00:00";

        isCountingDown = false;

    }

    private string FormatTime(float timeInSeconds)
    {
        int minutes = Mathf.FloorToInt(timeInSeconds / 60);
        int seconds = Mathf.FloorToInt(timeInSeconds % 60);
        return string.Format("{0:00}:{1:00}", minutes, seconds);
    }

    #region tournament completed

    public void checkprizes()
    {
        m_JoinButton.GetComponent<Button>().onClick.RemoveAllListeners();
        m_ButtonText.text = "Check Prize";
        m_JoinButton.interactable = true;
        m_JoinButton.onClick.AddListener(() => prize());
    }

    public void prize()
    {
        for (int i = 0; i < wincontent.childCount; i++)
        {
            Destroy(wincontent.GetChild(i));
        }
        Debug.Log("RES_Check + Prize");
        StartCoroutine(TournamentPrizeList(m_id.ToString()));
    }

    public IEnumerator TournamentPrizeList(string id)
    {
        string Url = Configuration.GameTournamentPrizes + id;
        Debug.Log("RES_Check + URL " + Url);
        UnityWebRequest www = UnityWebRequest.Get(Url);
        yield return www.SendWebRequest();
        if (www.result == UnityWebRequest.Result.Success)
        {
            var responseText = www.downloadHandler.text;
            Debug.Log("Res_Value + Tournament Prizes: " + responseText);
            winResponse resp = JsonConvert.DeserializeObject<winResponse>(responseText);
            for (int i = 0; i < resp.winners.Count; i++)
            {
                GameObject go = Instantiate(winprefab, wincontent);
                go.transform.GetChild(1).GetComponent<TextMeshProUGUI>().text = resp.winners[i].user_name;
                go.transform.GetChild(2).GetComponent<TextMeshProUGUI>().text = resp.winners[i].position.ToString();
                go.transform.GetChild(3).GetComponent<TextMeshProUGUI>().text = resp.winners[i].amount.ToString();
            }
            winpanel.SetActive(true);
        }
        else
        {
            Debug.Log(www.error);
        }
        yield return null;
    }

    #endregion


}
[System.Serializable]
public class TournamentParticipateResponse
{
    public string message;
    public int code;
}
[System.Serializable]
public class Prize
{
    public int id;
    public int tournament_id;
    public int from_position;
    public int to_position;
    public string players;
    public string winning_price;
    public int given_in_round;
    public DateTime added_date;
    public object updated_date;
    public int isDeleted;
}
[System.Serializable]
public class Tournament_Info
{
    public string message;
    public TournamentInfo tournament;
    public int code;
}
[System.Serializable]
public class Round
{
    public int id;
    public int tournament_id;
    public string start_date;
    public string start_time;
    public int round;
    public int winner_user_count;
    public string table_players_info;
    public string deal_info;
    public int status;
    public DateTime added_date;
    public object updated_date;
    public int isDeleted;
}
[System.Serializable]
public class TournamentInfo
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
    public object is_mega_tournament;
    public int is_completed;
    public int total_participants;
    public List<Round> rounds;
    public List<Prize> prizes;
}
