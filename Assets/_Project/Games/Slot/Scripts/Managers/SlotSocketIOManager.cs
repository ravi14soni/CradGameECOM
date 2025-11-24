using System;
using System.Collections;
using System.Collections.Generic;
using Best.SocketIO;
using Best.SocketIO.Events;
using DG.Tweening;
using Newtonsoft.Json;
using TMPro;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;
using Mkey;
public class SlotSocketIOManager : MonoBehaviour
{ 
    private string CustomNamespace = "/slot_game";
    public bool IsConnection;
    private SocketManager Manager;
    public TextMeshProUGUI timertext;
    public Slot_RootObject slotData;
    [SerializeField] mainLogic _slotManager;
    [SerializeField] SlotUiManager uiManager;
    internal bool recievedResponse;
    [SerializeField]
    Button DisconnectQuit;

    private void OnEnable()
    {
        var url = Configuration.BaseSocketUrl;
        Debug.Log("URL+ " + url);
        Manager = new SocketManager(new Uri(url));
        var customNamespace = Manager.GetSocket(CustomNamespace);
        customNamespace.On<ConnectResponse>(SocketIOEventTypes.Connect, OnConnected);
        customNamespace.On(SocketIOEventTypes.Disconnect, OnDisconnected);
        customNamespace.On<string>("slot_game_timer", OnSlot_TimerResponse);
        customNamespace.On<string>("slot_game_status", OnSlot_StatusResponse);
        Manager.Open();
        _slotManager.spinButton.onClick.AddListener(PutBet);
        string walletString = PlayerPrefs.GetString("wallet");
        if (float.TryParse(walletString, out float walletBalance))
        {

            _slotManager.SetMainBalance(walletBalance);
        }
        else
        {
            Debug.LogWarning("Failed to parse wallet balance: " + walletString);
            _slotManager.SetMainBalance(0);
        }
        DisconnectQuit.onClick.AddListener(Disconnect);
    }


    public void PutBet()
    {

        _slotManager.spinButton.interactable = false;
         StartCoroutine(PlaceBet());
    }

    public IEnumerator PlaceBet()
    {
        if (_slotManager.GetMainBalance() >= 0)
        {
            _slotManager.startSpin();
            string url = SlotConfig.SlotPlacebet;
            float maxPayout = _slotManager.currentBet * _slotManager.LinesCount;
            Debug.Log(url);
            WWWForm form = new WWWForm();
            form.AddField("user_id", Configuration.GetId());
            form.AddField("token", Configuration.GetToken());
            form.AddField("amount", _slotManager.currentBet);
            form.AddField("max_amount",maxPayout.ToString());
            UnityWebRequest www = UnityWebRequest.Post(url, form);
            www.SetRequestHeader("Token", Configuration.TokenLoginHeader);
            yield return www.SendWebRequest();
            if (www.result == UnityWebRequest.Result.Success)
            {
                var responseText = www.downloadHandler.text;
                CommonUtil.CheckLog($"+ PlaceBetResponse Amount:{_slotManager.currentBet}" + responseText);

                var jsonResponse = JsonUtility.FromJson<SlotPlaceBetResponse>(responseText);

                if (jsonResponse.code == 402)
                {
                    _slotManager.spinButton.interactable = true;
                    CommonUtil.ShowToast(jsonResponse.message);
                }
                if (jsonResponse.code == 406)
                {
                    _slotManager.spinButton.interactable = true;
                    CommonUtil.ShowToast(jsonResponse.message);
                }
                else
                {
                    if (jsonResponse.code == 200)
                    {
                        recievedResponse = true;
                        _slotManager.SetMoneyToGive(jsonResponse.win_amount);
                        _slotManager.SetSlotID(jsonResponse.slot_id);
                        PlayerPrefs.SetString("wallet", jsonResponse.wallet.ToString());
                        _slotManager.SetMainBalance(jsonResponse.wallet);
                    }
                }
            }
            else
            {
                Debug.Log(www.error);
            }
            CommonUtil.CheckLog("RES_Check + API-Call + PlaceBet");
        }
        else
        {
            _slotManager.spinButton.interactable = true;
            uiManager.ShowLowBalancePopUp();
        }
    }

    internal void sendPayout(float payout)
    {
        Debug.Log(payout+" sent to server");
        StartCoroutine(SendResultWithAmount(payout));
    }
    
    internal IEnumerator SendResultWithAmount(float currentpayout)
    {
        string url = SlotConfig.SlotPayout;
        Debug.Log(url);
        string slotid = _slotManager.GetSlotID();
        Debug.Log(slotid);
        WWWForm form = new WWWForm();
        form.AddField("user_id", Configuration.GetId());
        form.AddField("token", Configuration.GetToken());
        form.AddField("payout", currentpayout.ToString("f2"));
        form.AddField("slot_id", slotid);
        UnityWebRequest www = UnityWebRequest.Post(url, form);
        www.SetRequestHeader("Token", Configuration.TokenLoginHeader);
        Debug.Log(Configuration.TokenLoginHeader);
        yield return www.SendWebRequest();
        if (www.result == UnityWebRequest.Result.Success)
        {
            Debug.Log("Bet Placed!!!");
            var responseText = www.downloadHandler.text;
            CommonUtil.CheckLog($"+ PlaceBetResponse Amount:{_slotManager.currentBet}" + responseText);

            var jsonResponse = JsonUtility.FromJson<SlotPlaceBetResponse>(responseText);

            if (jsonResponse.code == 402)
            {

                CommonUtil.ShowToast(jsonResponse.message);
            }
            if (jsonResponse.code == 406)
            {

                CommonUtil.ShowToast(jsonResponse.message);
            }
            else
            {
                if (jsonResponse.code == 200)
                {
                    if (!_slotManager.isFreeSpin)
                    {
                        _slotManager.SetMainBalance(jsonResponse.wallet);
                    }
                    Debug.Log(jsonResponse.win_amount);

                }
            }
        }
        else
        {
            Debug.Log(www.error);
        }
        CommonUtil.CheckLog("RES_Check + API-Call + PlaceBet");

    }



    private void OnConnected(ConnectResponse response)
    {
        Debug.Log($"OnConnected!!{response.sid}");
    }

    private void OnDisconnected()
    {
        Debug.Log($"Disconnected!!");
        Manager.Close();
    }

    public void OnDisconnect()
    {
        Debug.Log($"Disconnected!!");
        Manager.Close();
    }

    public void Disconnect()
    {
        Manager.Close();
        var customNamespaceSocket = Manager.GetSocket(CustomNamespace);
        customNamespaceSocket.Disconnect();
        Debug.Log("Disconnected: ");
        SceneLoader.Instance.LoadDynamicScene("HomePage.unity");
    }
    
     private void OnSlot_StatusResponse(string args)
    {
        // Debug.Log("JSON:" + args);
        Debug.Log("done");
        slotData = JsonUtility.FromJson<Slot_RootObject>(args);
        // var slotData = JsonConvert.DeserializeObject<Slot_RootObject_ForPayline>(args);
        try
        {

        }
        catch (System.Exception ex)
        {

        }
    }

    private void OnSlot_TimerResponse(string args)
    {
        //  try
        // {
        //     timertext.text = args;
        // }
        // catch (System.Exception ex)
        // {
        //     Debug.LogError(ex.ToString());
        // }
    }

}
