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
public class TeenPattiRootObject
{
    public string message;
    public int table_id;
    public List<TeenPTableData> table_data;
    public int code;
}

[Serializable]
public class joinTPRootObject
{
    public string message;
    public int code;
}

[Serializable]
public class TeenPTableData
{
    public string id;
    public string table_id;
    public string user_id;
    public string seat_position;
    public string added_date;
    public string updated_date;
    public string isDeleted;
    public string user_type;
    public string name;
    public string mobile;
    public string profile_pic;
    public string wallet;
}

public class TeenPattiPrivateHandler : MonoBehaviour
{
    public Slider slider;
    public TextMeshProUGUI chipstext1,
        chipstext2,
        valueText,
        minvalue,
        maxvalue,
        potvalue,
        maxbet;
    public TMP_InputField joincode;
    public TeenPattiData data;
    public TMP_InputField bootinputfield;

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
            bootinputfield.onValueChanged.AddListener(PrintCustomValue);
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
            valueText.text = "Boot Amount: " + value.ToString();
            maxbet.text = "Max Blind: " + (int.Parse(value.ToString()) * 32).ToString();
            potvalue.text = "Pot Limit: " + (int.Parse(value.ToString()) * 256).ToString();
        }
    }

    void PrintCustomValue(string value)
    {
        Debug.Log("Slider Value: " + value);

        if (valueText != null)
        {
            valueText.text = "Boot Amount: " + value.ToString();
            maxbet.text = "Max Blind: " + (int.Parse(value.ToString()) * 32).ToString();
            potvalue.text = "Pot Limit: " + (int.Parse(value.ToString()) * 256).ToString();
        }
    }

    public void createtable()
    {
        data.boot_value = valueText.text;
        StartCoroutine(PostGetPrivateTable());
    }

    IEnumerator PostGetPrivateTable()
    {
        string url = Configuration.Url + "game/get_private_table";
        int boot = 0;

        #region Regex Int for boot value

        string bootstring = data.boot_value;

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
        form.AddField("boot_value", boot);

        Debug.Log(
            "RES_Check + user_id: "
                + Configuration.GetId()
                + " boot_value: "
                + boot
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
                TeenPattiRootObject tpdata = new TeenPattiRootObject();
                tpdata = JsonConvert.DeserializeObject<TeenPattiRootObject>(response);

                if (tpdata.code == 200 || tpdata.code == 406)
                {
                    PlayerPrefs.SetString("table_id", tpdata.table_id.ToString());
                    PlayerPrefs.SetString("create", "create");
                    //SceneManager.LoadSceneAsync("TeenPatti_GamePlay");
                    this.GetComponent<GameSelection>().loaddynamicscenebyname("TeenPatti_GamePlay.unity");
                    //SceneManager.LoadSceneAsync("TeenPatti_GamePlay_Private");

                }
                else
                {
                    showtoastmessage(tpdata.message);
                }
            }
        }
    }

    public void JoinTPPrivate()
    {
        StartCoroutine(PostJoinTPTable());
    }

    IEnumerator PostJoinTPTable()
    {
        string url = Configuration.teenpattijointable;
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
                joinTPRootObject tpjoin = new joinTPRootObject();

                tpjoin = JsonConvert.DeserializeObject<joinTPRootObject>(response);

                if (tpjoin.code == 200 || tpjoin.code == 406)
                {
                    PlayerPrefs.SetString("table_id", joincode.text);
                    PlayerPrefs.SetString("join", "join");
                    this.GetComponent<GameSelection>().loaddynamicscenebyname("TeenPatti_GamePlay.unity");
                    //SceneManager.LoadSceneAsync("TeenPatti_GamePlay");
                    //SceneManager.LoadSceneAsync("TeenPatti_GamePlay_Private");
                }
            }
        }
    }

    public void showtoastmessage(string message)
    {
        Toast.Show(message, 3f);
    }
}
