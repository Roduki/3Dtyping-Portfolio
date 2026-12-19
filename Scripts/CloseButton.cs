using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CloseButton : MonoBehaviour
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
        
    }

    public void CloseClick()
    {
        this.CanvasSettings.SetActive(false);
    }
}
