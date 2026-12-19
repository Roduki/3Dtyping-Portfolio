using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;

public class GetScore : MonoBehaviour
{
    // Start is called before the first frame update
    [System.Obsolete]
    void Start()
    {
        StartCoroutine(APIGet());
    }

    [System.Obsolete]
    // Update is called once per frame
    void Update()
    {
        //StartCoroutine(APIGet());
    }

    [System.Obsolete]
    IEnumerator APIGet()
    {
        string url = "https://example.com/ranking/server.cgi";
        UnityWebRequest request = UnityWebRequest.Get(url);
        // データをJSONで受け取りたいのでHeaderをセット
        request.SetRequestHeader("Content-Type", "application/json");
        yield return request.SendWebRequest();
        if (request.isNetworkError || request.isHttpError)
        {
            // エラーが起きた場合はエラー内容を表示
            Debug.Log(request.error);
        }
        else
        {
            // レスポンスをテキストで表示
            Debug.Log(request.downloadHandler.text);
            // もし画像データなどの場合はバイトデータとして受け取る
            byte[] results = request.downloadHandler.data;
        }
    }
}
