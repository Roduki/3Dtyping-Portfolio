using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class settingsButton : MonoBehaviour
{
    public GameObject CanvasSettings;

    // Start is called before the first frame update
    void Start()
    {
        this.CanvasSettings = GameObject.Find("CanvasSettings");
    }

    // Update is called once per frame
    void Update()
    {
        //if (this.CanvasSettings.activeSelf)
        //{
        //    if (Input.GetMouseButtonDown(0))
        //    {
        //        this.CanvasSettings.SetActive(false);
        //    }
        //}
    }

    public void SettingsClick()
    {
        this.CanvasSettings.SetActive(true);
    }
}
