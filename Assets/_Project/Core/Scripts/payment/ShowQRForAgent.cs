using System.Collections.Generic;
using System.Threading.Tasks;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ShowQRForAgent : MonoBehaviour
{
    public Image QRimage;
    public TMP_InputField UTRtMP_InputField;
    public string AgentId;
    public Image UploadedImage;
    public GameObject UploadedImageLogo;

    public void ShowQR(string imageurl)
    {
        GetImageByName(imageurl);
    }

    public async void GetImageByName(string imagename)
    {
        string profile_url = Configuration.BaseUrl + "uploads/banner/" + imagename;
        SpriteManager.Instance.AgentQR_image = await ImageUtil.Instance.GetSpriteFromURLAsync(
            profile_url
        );
        QRimage.sprite = SpriteManager.Instance.AgentQR_image;
    }
    public async Task OnSubmitData()
    {
        UTRtMP_InputField.text = "";
        if (string.IsNullOrEmpty(UTRtMP_InputField.text))
        {
            LoaderUtil.instance.ShowToast("Please enter UTR Address");
            return;
        }

        // Check if payment screenshot is missing
        if (string.IsNullOrEmpty(SpriteManager.Instance.base64forAgentSS))
        {
            LoaderUtil.instance.ShowToast("Please upload the Screen Shot of your payment");
            return;
        }

        await Payment_API();
    }
    public async Task Payment_API()
    {
        string Url = Configuration.AgentAddPaymentProof;
        CommonUtil.CheckLog("RES_Check + API- AddPaymentProof ");

        var formData = new Dictionary<string, string>
        {
            { "user_id", Configuration.GetId() },
            { "token", Configuration.GetToken() },
            { "txn_id", UTRtMP_InputField.text },
            { "agent_id", AgentId },
            { "image", SpriteManager.Instance.base64forAgentSS },
        };
        UPISuccessResponse response = new UPISuccessResponse();
        response = await APIManager.Instance.Post<UPISuccessResponse>(Url, formData);
        if (response.code == 200)
        {
            LoaderUtil.instance.ShowToast(response.message);
            DOVirtual.DelayedCall(2f, () =>
            {
                gameObject.SetActive(false);
            });
        }
        else
        {
            LoaderUtil.instance.ShowToast(response.message);
        }
    }
    public void OnUpdateScreenShotButtonClick(string target)
    {
        ImageUtil.Instance.OpenGallery(target, UploadedImage, UploadedImageLogo);
    }
}
