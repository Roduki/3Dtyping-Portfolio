using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Button : MonoBehaviour
{
    // Start is called before the first frame update

    public GameObject CanvasSettings;

    public static string Difficulty = "";

    void Start()
    {
        this.CanvasSettings = GameObject.Find("CanvasSettings");
        Invoke("DelayMethod", 0.000000001f);
    }

    void Update()
    {
        
    }


    public void OnClick()
    {
        Difficulty = "easy";
    }

    public static string GetScore()
    {
        return Difficulty;
    }

    public void DelayMethod()
    {
        this.CanvasSettings.SetActive(false);
    }
}
