using System.Collections;
using System.Collections.Generic;
using AndroApps;
using EasyUI.Toast;
using TMPro;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;
#if !UNITY_WEBGL
using QRCoder;
#endif

public class Crypto : MonoBehaviour
{
#if !UNITY_WEBGL
#endif
    public TMP_InputField amounttext;
    public GameObject qrCodeImage;
    public GameObject loading,
        copy;

    public TextMeshProUGUI addresstext,
        paynowtext;
    public Sprite defaultss;

    public string m_Amount;
    public string m_coin;

    private void OnEnable()
    {
        // reset();
        // amounttext.onValueChanged.AddListener(
        //     delegate
        //     {
        //         reset();
        //     }
        // );
        //amounttext.text = m_Amount;
        reset();
        OnRedeem();
    }

    public void reset()
    {
        qrCodeImage.GetComponent<Image>().sprite = defaultss;
        loading.SetActive(false);
        addresstext.gameObject.SetActive(false);
        copy.SetActive(false);
        //qrCodeImage.transform.GetChild(2).gameObject.SetActive(true);
        // paynowtext.gameObject.SetActive(true);
        //// PlaceholderTxt.SetActive(true);
        // HandleInputValueChanged(amounttext.text);
    }

    public void OnRedeem()
    {
        Debug.Log("OnWithdrawalLog: ");
        loading.gameObject.SetActive(true);
        StartCoroutine(PostRedeem(Configuration.GetId(), Configuration.GetToken()));
    }

    void Start()
    {
        if (amounttext == null)
        {
            return;
        }

        amounttext.onValueChanged.AddListener(HandleInputValueChanged);
    }

    void HandleInputValueChanged(string input)
    {
        paynowtext.text = input;
        // if (float.TryParse(input, out float number))
        // {
        //     float result = number / float.Parse(Configuration.getdollar());

        //     Debug.Log("RES_Check + Dollar Value " + float.Parse(Configuration.getdollar()));

        //     paynowtext.text = result.ToString();

        //     paynowtext.gameObject.SetActive(true);

        //     Debug.Log("RES_Check + Result: " + paynowtext.text);
        // }
        // else
        // {
        //     Debug.LogWarning("Invalid input, please enter a valid number.");
        // }
    }

    public IEnumerator PostRedeem(string Id, string Token) //string Token)
    {
        string Url = Configuration.CryptoPayment;
        WWWForm form = new WWWForm();

        Debug.Log("Url" + Url);

        form.AddField("user_id", Id);
        form.AddField("token", Token);
        form.AddField("amount", m_Amount);
        form.AddField("coin", m_coin);

        Debug.Log($"Form Data:\nuser_id: {Id}\ntoken: {Token}\namount: {m_Amount}\ncoin: {m_coin}");


        UnityWebRequest www = UnityWebRequest.Post(Url, form);
        www.SetRequestHeader("Token", Configuration.TokenLoginHeader);

        yield return www.SendWebRequest();

        if (www.result == UnityWebRequest.Result.Success)
        {
            var responseText = www.downloadHandler.text;
            Debug.Log("Response WithdrawalLog : " + responseText);
            PaymentData paymentdata = JsonUtility.FromJson<PaymentData>(responseText);
            if (paymentdata.code == 200)
            {
                addresstext.text = paymentdata.pay_address;
                copy.SetActive(true);
                //  qrCodeImage.transform.GetChild(2).gameObject.SetActive(false);
                addresstext.gameObject.SetActive(true);
                paynowtext.text = "Pay now " + paymentdata.pay_amount + " " + paymentdata.coin_type;
#if UNITY_WEBGL
                StartCoroutine(GenerateQRCode(paymentdata.pay_address));
#elif UNITY_ANDROID
                GenerateAndDisplayQRCode(paymentdata.pay_address);
#endif

            }
            else
            {
                showtoastmessage(paymentdata.message);
            }
        }
        else
        {
            Debug.Log("Error: " + www.error);
        }
    }

    public void showtoastmessage(string message)
    {
        Toast.Show(message, 3f);
    }
    IEnumerator GenerateQRCode(string text)
    {
        //string url = $"https://chart.googleapis.com/chart?chs=200x200&cht=qr&chl={WWW.EscapeURL(text)}";
        string url = $"https://api.qrserver.com/v1/create-qr-code/?size=200x200&data={WWW.EscapeURL(text)}";

        //        Debug.LogError("url: of Address:" + url);

        using (WWW www = new WWW(url))
        {
            yield return www;
            if (string.IsNullOrEmpty(www.error))
            {
                Texture2D texture = new Texture2D(200, 200);
                www.LoadImageIntoTexture(texture);
                //qrCodeImage.texture = texture;
                Sprite qrSprite = Sprite.Create(texture, new Rect(0, 0, texture.width, texture.height), new Vector2(0.5f, 0.5f));

                // Assign to Image component
                qrCodeImage.GetComponent<Image>().sprite = qrSprite;

                loading.SetActive(false);
                qrCodeImage.gameObject.SetActive(true);
                paynowtext.gameObject.SetActive(true);
            }
            else
            {
                Debug.LogError("Failed to load QR Code: " + www.error);
            }
        }
    }

#if !UNITY_WEBGL
    void GenerateAndDisplayQRCode(string text)
    {
        QRCodeGenerator qrGenerator = new QRCodeGenerator();
        QRCodeData qrCodeData = qrGenerator.CreateQrCode(text, QRCodeGenerator.ECCLevel.Q);
        Texture2D qrCodeTexture = QRCodeHelper.GetQRCodeAsTexture2D(qrCodeData, 20);

        qrCodeImage.GetComponent<Image>().sprite = Sprite.Create(
            qrCodeTexture,
            new Rect(0, 0, qrCodeTexture.width, qrCodeTexture.height),
            new Vector2(0.5f, 0.5f)
        );
        loading.SetActive(false);
        qrCodeImage.gameObject.SetActive(true);
        paynowtext.gameObject.SetActive(true);
    }
#endif

    public void copytext()
    {
        GUIUtility.systemCopyBuffer = addresstext.text;
        showtoastmessage("Address Copied");
    }
}

[System.Serializable]
public class PaymentData
{
    public int order_id;
    public string Total_Amount;
    public string payment_id;
    public string pay_address;
    public float pay_amount;
    public string coin_type;
    public string message;
    public int code;
}
