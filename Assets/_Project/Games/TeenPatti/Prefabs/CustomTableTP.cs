using System.Collections;
using AndroApps;
using EasyUI.Toast;
using Newtonsoft.Json;
using TMPro;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class CustomTableTP : MonoBehaviour
{
    public Slider slider;

    public TextMeshProUGUI chipstext1,
        valueText,
        minvalue,
        maxvalue;
    public RummyScriptable rum;
    public TMP_InputField joincode;
    public TMP_InputField bootinputfield;

    private float m_bootValue;
    private void OnEnable()
    {
        chipstext1.text = "You have " + Configuration.GetWallet() + " chips";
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
        StartCoroutine(PostGetCustomTable());
    }

    IEnumerator PostGetCustomTable()
    {
        string url = Configuration.Url + "game/get_customise_table";
        int boot = 0;
        bool send = false;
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
        if (send)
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
                    Debug.Log("RES_Check + Private Response: " + response);
                    PrivateRummyTable table = new PrivateRummyTable();
                    table = JsonConvert.DeserializeObject<PrivateRummyTable>(response);

                    if (table.code == 200 || table.code == 406)
                    {
                        //SceneManager.LoadSceneAsync("TeenPatti_GamePlay_Private");
                        this.GetComponent<GameSelection>().loaddynamicscenebyname("TeenPatti_GamePlay.unity");
                    }
                    else
                    {
                        showtoastmessage(table.message);
                    }
                }
            }
        }
    }

    public void showtoastmessage(string message)
    {
        Toast.Show(message, 3f);
    }
}
