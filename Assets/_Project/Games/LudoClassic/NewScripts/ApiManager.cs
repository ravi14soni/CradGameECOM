using System.Collections;
using System.Collections.Generic;
using Newtonsoft.Json;
using UnityEngine;
using UnityEngine.Networking;

public class ApiManager : MonoBehaviour
{
    public string noOfPlayers;
    public ReciveTableClass reciveTableClass;
    public List<GameObject> listofroom;
    public RoomPrefabController roomPrefabController;
    public Transform roomTransform;

    public void ClickOnGetLobbyBtn(string no_of_players)
    {
        noOfPlayers = no_of_players;

        if (listofroom.Count == 0)
            StartCoroutine(LudoPostRequest(Configuration.ludoGetLobby));
        else
        {
            for (int i = 0; i < listofroom.Count; i++)
            {
                listofroom[i]
                    .GetComponent<RoomPrefabController>()
                    .SetPrefabData("existing", int.Parse(noOfPlayers));
            }
        }
    }

    IEnumerator LudoPostRequest(string url)
    {
        Debug.Log("RES_Check Call LudoPostRequest() API");
        if (listofroom.Count > 0)
        {
            for (int i = 0; i < listofroom.Count; i++)
            {
                Destroy(listofroom[i]);
            }
            listofroom.Clear();
        }

        WWWForm form = new WWWForm();
        form.AddField("user_id", Configuration.GetId());
        form.AddField("no_of_players", noOfPlayers);
        form.AddField("token", Configuration.GetToken());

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
                Debug.LogError("RES_Value + Error: " + request.error);
            }
            else
            {
                string response = request.downloadHandler.text;
                Debug.Log("RES_Value + Ludo table_list Response: " + response);
                reciveTableClass = JsonConvert.DeserializeObject<ReciveTableClass>(response);

                for (int i = 0; i < reciveTableClass.table_data.Count; i++)
                {
                    RoomPrefabController roomPrefab = Instantiate(
                        roomPrefabController,
                        roomTransform,
                        false
                    );
                    roomPrefab.SetPrefabData(
                        reciveTableClass.table_data[i].boot_value,
                        int.Parse(noOfPlayers)
                    );
                    listofroom.Add(roomPrefab.gameObject);
                }
            }
        }
    }

    public void CallLudoGetStatusApi()
    {
        Debug.Log(
            "<color=yellow>RES_Value + Ludo + Get Status API URL : </color>"
                + Configuration.ludoGetStatus
        );
        StartCoroutine(LudoPostGetStatus(Configuration.ludoGetStatus));
    }

    IEnumerator LudoPostGetStatus(string url)
    {
        Debug.Log("RES_Check Call LudoPostGetStatus API");

        WWWForm form = new WWWForm();

        Debug.Log(
            $"<color=yellow>RES_Value + Ludo + User ID = {Configuration.GetId()} \n Token = {Configuration.GetToken()} \n TokenLoginHeader = {Configuration.TokenLoginHeader}: </color>"
        );
        form.AddField("user_id", Configuration.GetId());
        form.AddField("token", Configuration.GetToken());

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
                Debug.LogError("RES_Value + Error: " + request.error);
            }
            else
            {
                string response = request.downloadHandler.text;
                Debug.Log(
                    "<color=blue>RES_Value + Ludo + Get Status Response: </color>" + response
                );
            }
        }
    }
}

// Root myDeserializedClass = JsonConvert.DeserializeObject<Root>(myJsonResponse);
[System.Serializable]
public class ReciveTableClass
{
    public string message;
    public List<TableData1> table_data;
    public int code;
}

[System.Serializable]
public class TableData1
{
    public string id;
    public string room_id;
    public string boot_value;
    public string maximum_blind;
    public string chaal_limit;
    public string pot_limit;
    public string added_date;
    public string updated_date;
    public string isDeleted;
    public string online_members;
    public string no_of_players;
}
