using System;
using System.Collections.Generic;
using Best.SocketIO;
using Best.SocketIO.Events;
using Newtonsoft.Json;
using UnityEngine;

public class LudoManager : MonoBehaviour
{
    public static LudoManager instance;
    public ApiManager ludoApiManager;
    private string CustomNamespace = "/ludo_old";
    private SocketManager Manager;

    public LudoGetTableResData ludoGetTableResData;
    public string selectedBootAmount;

    void Awake()
    {
        if (instance == null)
            instance = this;
    }

    public void ClickOnDisconnect()
    {
        // Manager.Close();
        SendDiceRollong(5.ToString());
    }

    public void ClickOnPlayButton(string bootAmount)
    {
        selectedBootAmount = bootAmount;

        Debug.Log("RES_Check Selected Lobby Amount = " + selectedBootAmount);

        var url = Configuration.BaseSocketUrl;
        Manager = new SocketManager(new Uri(url));
        var customNamespace = Manager.GetSocket(CustomNamespace);
        customNamespace.On<ConnectResponse>(SocketIOEventTypes.Connect, OnConnected);
        customNamespace.On(SocketIOEventTypes.Disconnect, OnDisconnected);
        customNamespace.On<string>("get-table", OnLudo_GetTable);
        customNamespace.On<string>("trigger", OnLudo_Trigger);
        customNamespace.On<string>("message", OnLudo_Message);
        Manager.Open();
    }

    private void OnConnected(ConnectResponse resp)
    {
        Debug.Log("Connect : " + resp.sid);
        SendGetTable(selectedBootAmount);
    }

    public void OnDisconnected()
    {
        Debug.Log("Disconnected!");
    }

    private void OnLudo_Trigger(string args)
    {
        Debug.Log("RES_Value + Ludo + Trigger :" + args);
        ludoApiManager.CallLudoGetStatusApi();
    }

    private void OnLudo_GetTable(string args)
    {
        Debug.Log("RES_Value + Ludo + get-table :" + args);
        ludoGetTableResData = JsonConvert.DeserializeObject<LudoGetTableResData>(args);
    }

    public void SendGetTable(string bootAmount)
    {
        var customNamespace = Manager.GetSocket(CustomNamespace);
        EmitLudoGetTableData jsonData = new EmitLudoGetTableData();
        try
        {
            jsonData.user_id = Configuration.GetId();
            jsonData.token = Configuration.GetToken();
            jsonData.boot_value = bootAmount;
            jsonData.invite_code = "123";
            string jsonStr = JsonUtility.ToJson(jsonData);
            customNamespace.Emit("get-table", jsonData);
            Debug.Log("RES_CHECK + Emit-get-table");
            Debug.Log("RES_VALUE" + "Emit-get-table - " + jsonStr);
        }
        catch (System.Exception e)
        {
            Debug.LogError(e.ToString());
        }
    }

    public void SendDiceRollong(string diceValue)
    {
        var customNamespace = Manager.GetSocket(CustomNamespace);
        EmitDiceRotate jsonData = new EmitDiceRotate();
        try
        {
            jsonData.user_id = Configuration.GetId();
            jsonData.token = Configuration.GetToken();
            jsonData.diceValue = diceValue;
            jsonData.counter = "123";
            string jsonStr = JsonUtility.ToJson(jsonData);
            customNamespace.Emit("message", jsonData);
            Debug.Log("RES_CHECK + Emit-message");
            Debug.Log("RES_VALUE" + "Emit-message - " + jsonStr);
        }
        catch (System.Exception e)
        {
            Debug.LogError(e.ToString());
        }
    }

    private void OnLudo_Message(string args)
    {
        Debug.Log("RES_Value + Ludo + message: " + args);
    }
}

[System.Serializable]
public class EmitDiceRotate
{
    public string user_id;
    public string token;
    public string diceValue;
    public string counter;
}

[System.Serializable]
public class EmitLudoGetTableData
{
    public string user_id;
    public string token;
    public string boot_value;
    public string invite_code;
}

// Root myDeserializedClass = JsonConvert.DeserializeObject<Root>(myJsonResponse);
[System.Serializable]
public class LudoGetTableResData
{
    public string message;
    public List<LudoGetTableRes> table_data;
    public int code;
}

[System.Serializable]
public class LudoGetTableRes
{
    public string id;
    public string ludo_table_id;
    public string user_id;
    public string seat_position;
    public string game_amount;
    public string added_date;
    public string updated_date;
    public string isDeleted;
    public string user_type;
    public string name;
    public string mobile;
    public string profile_pic;
    public string wallet;
}
