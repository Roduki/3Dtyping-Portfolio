using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Networking;

public class SendScore : MonoBehaviour
{

    GameDirector Gamedirector;
    ball ball;
    GameObject ranking;

    // Start is called before the first frame update
    void Start()
    {
        Gamedirector = GameObject.Find("GameDirector").GetComponent<GameDirector>();
        ball = GameObject.Find("Sphere").GetComponent<ball>();
        this.ranking = GameObject.Find("ranking");
    }

    // Update is called once per frame
    void Update()
    {

    }

    private const string URL = "https://example.com/ranking/server.cgi";

    public void OnSendScore()
    {
        StartCoroutine("OnSend", URL);
    }

    [System.Obsolete]
    IEnumerator OnSend(string url)
    {
        //POSTする情報
        WWWForm form = new WWWForm();
        if (this.Gamedirector.Endless2 == false)
        {
            form.AddField("score", Gamedirector.score.ToString());
            form.AddField("difficult", ball.Difficulty2);
            form.AddField("inputmode", Gamedirector.mode);
        }

        UnityWebRequest webRequest = UnityWebRequest.Post(url, form);
        webRequest.downloadHandler = new DownloadHandlerBuffer();
        yield return webRequest.SendWebRequest();
        //エラーが出ていないかチェック
        if (webRequest.isNetworkError)
        {
            //通信失敗
            Debug.Log(webRequest.error);
        }
        else
        {
            //通信成功
            Debug.Log(webRequest.downloadHandler.text);
            ranking.GetComponent<Text>().text = (webRequest.downloadHandler.text);
        }
    }
}
