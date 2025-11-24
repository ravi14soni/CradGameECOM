using System;
using System.Collections;
using System.Collections.Generic;
using AndroApps;
using EasyUI.Toast;
using Newtonsoft.Json;
using TMPro;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

[Serializable]
public class PrivateTableData
{
    public string id;
    public string table_id;
    public string user_id;
    public string seat_position;
    public string added_date;
    public string updated_date;
    public string isDeleted;
    public string name;
    public string mobile;
    public string profile_pic;
    public string wallet;
    public string user_type;
    public string no_of_players;
    public string boot_value;
}

[Serializable]
public class PrivateRummyTable
{
    public string message;
    public int table_id;
    public List<PrivateTableData> table_data;
    public string table_code;
    public int code;
}

[Serializable]
public class JoinRootObject
{
    public string message;
    public List<JoinTableData> table_data;
    public int code;
}

[Serializable]
public class JoinTableData
{
    public string id;
    public string table_id;
    public string user_id;
    public string seat_position;
    public string added_date;
    public string updated_date;
    public string isDeleted;
    public string name;
    public string mobile;
    public string profile_pic;
    public string wallet;
    public string user_type;
    public string no_of_players;
    public string boot_value;
}

public class PrivateTableHandler : MonoBehaviour
{
    public Slider slider;
    public TextMeshProUGUI chipstext1,
        chipstext2,
        valueText,
        minvalue,
        maxvalue;
    public RummyScriptable rum;
    public TMP_InputField joincode;
    public TMP_InputField bootinputfield;

    public GameSelection gameSelection;
    private float m_bootValue;

    private void OnEnable()
    {
        chipstext1.text = "You have " + Configuration.GetWallet() + " chips";
        chipstext2.text = "You have " + Configuration.GetWallet() + " chips";
    }

    void Start()
    {
        if (slider != null)
        {
            SetSliderRange(slider, 1, float.Parse(Configuration.GetWallet()));
            slider.onValueChanged.AddListener(PrintSliderValue);
        }
        else
        {
            Debug.LogError("Slider is not assigned.");
        }
    }

    void SetSliderRange(Slider slider, float minValue, float maxValue)
    {
        slider.minValue = minValue;
        minvalue.text = slider.minValue.ToString();
        slider.maxValue = maxValue;
        maxvalue.text = slider.maxValue.ToString();

        slider.value = minValue;

        PrintSliderValue(slider.value);
    }

    void PrintSliderValue(float value)
    {
        Debug.Log("Slider Value: " + value);

        if (valueText != null)
        {
            m_bootValue = value;
            valueText.text = "Boot Value: " + value.ToString();
        }
    }

    public void createtable()
    {
        rum.boot_value = m_bootValue.ToString();
        StartCoroutine(PostGetPrivateTable());
    }

    IEnumerator PostGetPrivateTable()
    {
        bool send = false;
        string url = Configuration.Url + "rummy/get_private_table";
        int boot = 0;
        #region Regex Int for boot value

        string bootstring = rum.boot_value;

        // Check if the bootstring is not null or empty and trim any whitespace
        if (!string.IsNullOrEmpty(bootstring))
        {
            bootstring = bootstring.Trim();

            // Print the value of bootstring for debugging
            Debug.Log("bootstring value: " + bootstring);

            // Use regex to extract the numeric part
            System.Text.RegularExpressions.Regex regex = new System.Text.RegularExpressions.Regex(
                @"\d+"
            );
            System.Text.RegularExpressions.Match match = regex.Match(bootstring);

            if (match.Success)
            {
                // Try to parse the extracted numeric part to an integer
                if (int.TryParse(match.Value, out boot))
                {
                    // Successfully parsed
                    Debug.Log("Parsed value: " + boot);
                }
                else
                {
                    // Handle the case where parsing fails
                    Debug.LogError("Failed to parse the extracted numeric part to an integer.");
                }
            }
            else
            {
                // Handle the case where no numeric part was found
                Debug.LogError("No numeric part found in bootstring.");
            }
        }
        else
        {
            // Handle the case where bootstring is null or empty
            Debug.LogError("bootstring is null or empty.");
        }

        #endregion

        WWWForm form = new WWWForm();
        Debug.Log("RES_Check + boot_value: " + valueText.text.GetType());
        form.AddField("user_id", Configuration.GetId());
        form.AddField("token", Configuration.GetToken());
        if (bootinputfield.text != string.Empty)
        {
            int bootamount = int.Parse(bootinputfield.text);
            float wallet = float.Parse(Configuration.GetWallet());
            if (bootamount > wallet)
            {
                send = false;
                showtoastmessage("You cannot enter an amount greater than your wallet");
            }
            else
            {
                send = true;
                form.AddField("boot_value", bootinputfield.text);
            }
        }
        else
        {
            send = true;
            form.AddField("boot_value", boot);
        }

        Debug.Log(
            "RES_Check + user_id: "
                + Configuration.GetId()
                + " boot_value: "
                + boot
                + " token: "
                + Configuration.GetToken()
        );

        if (send == true)
        {
            using (UnityWebRequest request = UnityWebRequest.Post(url, form))
            {
                if (Configuration.TokenLoginHeader != null)
                {
                    request.SetRequestHeader("Token", Configuration.TokenLoginHeader);
                }
                else
                {
                    Debug.LogError("Error: TokenLogIn is null.");
                    yield break;
                }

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
                    string response = request.downloadHandler.text;
                    Debug.Log("RES_Check + Create Private Table Response  Response: " + response);
                    PrivateRummyTable table = new PrivateRummyTable();
                    table = JsonConvert.DeserializeObject<PrivateRummyTable>(response);

                    if (table.code == 200)
                    {
                        rum.tableCode = table.table_data[0].table_id;
                        PlayerPrefs.SetString("Getpointboot", table.table_data[0].boot_value);
                        //SceneManager.LoadSceneAsync("Rummy_13_Private");
                        gameSelection.loaddynamicscenebyname("Rummy_13.unity");
                    }
                    else
                    {
                        showtoastmessage(table.message);
                    }
                }
            }
        }
    }

    public void JoinRummyPrivate()
    {
        StartCoroutine(PostJoinPrivateTable());
    }

    IEnumerator PostJoinPrivateTable()
    {
        string url = Configuration.Url + "rummy/join_table";
        WWWForm form = new WWWForm();
        Debug.Log("RES_Check + boot_value: " + valueText.text.GetType());
        form.AddField("user_id", Configuration.GetId());
        form.AddField("token", Configuration.GetToken());
        form.AddField("table_id", joincode.text);

        Debug.Log(
            "RES_Check + user_id: "
                + Configuration.GetId()
                + " boot_value: "
                + joincode.text
                + " token: "
                + Configuration.GetToken()
        );

        using (UnityWebRequest request = UnityWebRequest.Post(url, form))
        {
            if (Configuration.TokenLoginHeader != null)
            {
                request.SetRequestHeader("Token", Configuration.TokenLoginHeader);
            }
            else
            {
                Debug.LogError("Error: TokenLogIn is null.");
                yield break;
            }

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
                string response = request.downloadHandler.text;
                Debug.Log("RES_Check + Private Response: " + response);
                JoinRootObject table = new JoinRootObject();
                table = JsonConvert.DeserializeObject<JoinRootObject>(response);

                if (table.code == 200)
                {
                    rum.boot_value = table.table_data[0].boot_value;

                    //PlayerPrefs.SetString("Getpointplayer", response.table_data[0].no_of_players);
                    PlayerPrefs.SetString("Getpointboot", table.table_data[0].boot_value);
                    //SceneManager.LoadSceneAsync("Rummy_13");
                    gameSelection.loaddynamicscenebyname("Rummy_13.unity");
                }
                else if (table.code == 406)
                {
                    //SceneManager.LoadSceneAsync("Rummy_13");// you are alreay on
                    gameSelection.loaddynamicscenebyname("Rummy_13.unity");
                }
                else
                {
                    showtoastmessage(table.message);
                }
            }
        }
    }

    public void showtoastmessage(string message)
    {
        Toast.Show(message, 3f);
    }
}
