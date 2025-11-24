using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;

public class ViaAgent : MonoBehaviour
{
    public GameObject NoAgentFound;
    public Transform Content;
    public GameObject AgentNamePrefab;
    private List<GameObject> agnetlist = new List<GameObject>();
    public RootViaAgent agentinfo;

    public ShowQRForAgent showQRForAgent;

    void OnEnable()
    {
        AgentNamePrefab.SetActive(true);
        StartCoroutine(PaymentByAgent());
    }
    public IEnumerator PaymentByAgent()
    {
        if (agnetlist.Count > 0) agnetlist.ForEach(a => Destroy(a));
        string url = Configuration.paymentviaagnet;
        Debug.Log("RES_Check + API-Call + PaymentByAgent " + url);
        WWWForm form = new WWWForm();
        form.AddField("user_id", Configuration.GetId()); // before Configuration.GetId()
        form.AddField("token", Configuration.GetToken()); // before Configuration.GetToken()
        UnityWebRequest www = UnityWebRequest.Post(url, form);
        www.SetRequestHeader("Token", Configuration.TokenLoginHeader);
        yield return www.SendWebRequest();
        if (www.result == UnityWebRequest.Result.Success)
        {
            var responseText = www.downloadHandler.text;

            Debug.Log("Res_Value + PaymentByAgent: Response " + responseText);
            agentinfo = JsonUtility.FromJson<RootViaAgent>(responseText);

            if (agentinfo.data.Count > 0)
            {
                NoAgentFound.SetActive(false);
                for (int i = 0; i < agentinfo.data.Count; i++)
                {
                    var index = i;
                    var singleuser = Instantiate(AgentNamePrefab, Content);
                    singleuser.transform.GetChild(0).GetComponent<Text>().text = agentinfo.data[i].name;
                    agnetlist.Add(singleuser);
                    singleuser.GetComponent<Button>().onClick.AddListener(() => ShowQRImage(agentinfo.data[index].image, agentinfo.data[index].id));
                }
            }
            else
            {
                NoAgentFound.SetActive(true);
            }
        }
    }
    public void ShowQRImage(string image, string id)
    {
        Debug.Log("Res_check ShowQRImage" + image);
        showQRForAgent.gameObject.SetActive(true);
        showQRForAgent.AgentId = id;
        showQRForAgent.ShowQR(image);
    }

}
[System.Serializable]
public class DatumViaAgnet
{
    public string id;
    public string user_id;
    public string name;
    public string image;
    public string created_at;
    public string updated_at;
    public string isDeleted;
}
[System.Serializable]
public class RootViaAgent
{
    public string message;
    public int code;
    public string agent_name;
    public List<DatumViaAgnet> data;
}
