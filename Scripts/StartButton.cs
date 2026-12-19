using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class StartButton : MonoBehaviour
{
    GameObject attention;

    //Button Button;

    // Start is called before the first frame update
    void Start()
    {
        //Button = GameObject.Find("Button1").GetComponent<Button>();
        this.attention = GameObject.Find("attention");
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void StartClick()
    {
        if (Button.Difficulty != "")
        {
            SceneManager.LoadScene("MainScene");
        }
        else
        {
            this.attention.GetComponent<Text>().text = "難易度を選択してください";
        }
        
    }
}
