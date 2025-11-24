using System;
using System.Collections;
using System.Collections.Generic;
using AndroApps;
using Mkey;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;

public class Tournamenttypedata : MonoBehaviour
{
    public Image img;
    public Text txt;
    public string id;
    private List<TurnamentList> m_LocalList = new List<TurnamentList>();
    public TournamnetHandler handler;

    void OnEnable()
    {
        this.gameObject.GetComponent<Button>().onClick.AddListener(() => showtables());

        //  handler = GameObject.Find("Tournament_Manager").GetComponent<TournamnetHandler>();
    }

    public void showtables()
    {
        Debug.Log("ItemTextName" + txt.text);
        //PlayerPrefs.SetString("ItemTextName", txt.text);
        //SetHomePageDetails.instance.SetTournamentTextData();

        PlayerPrefs.SetString("tournament_type_id", id);
        //handler.GetTurnamentsList();
        SceneLoader.Instance.LoadDynamicScene("Select_Tournament.unity");
    }

    public void SetData(DataItem item)
    {
        txt.text = item.name;
        StartCoroutine(DownloadImage(item.image));
        id = item.id.ToString();
    }

    public IEnumerator DownloadImage(string ProfileAvatar)
    {
        string Url = Configuration.NotificationBannerImage;

        Debug.Log("Res_Check_Tournament_IMG " + Url + ProfileAvatar);

        using (UnityWebRequest webRequest = UnityWebRequestTexture.GetTexture(Url + ProfileAvatar))
        {
            yield return webRequest.SendWebRequest();
            if (webRequest.result == UnityWebRequest.Result.Success)
            {
                Debug.Log("DownloadImage In ");
                Texture2D downloadedTexture = DownloadHandlerTexture.GetContent(webRequest);
                img.sprite = Sprite.Create(
                    downloadedTexture,
                    new Rect(0, 0, downloadedTexture.width, downloadedTexture.height),
                    Vector2.zero
                );
            }
            else
            {
                Debug.Log("Error: " + webRequest.error);
            }
            long UsedMemory;
            UsedMemory = System.Diagnostics.Process.GetCurrentProcess().PagedMemorySize64;
            if (UsedMemory > 1073741824)
            {
                GC.Collect();
            }
            //yield return null;
        }
    }
}
