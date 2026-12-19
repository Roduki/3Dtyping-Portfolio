using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class nextbutton : MonoBehaviour
{

    GameObject CanvasDifficulty;
    GameObject CanvasDifficulty2;

    // Start is called before the first frame update
    void Start()
    {
        this.CanvasDifficulty = GameObject.Find("CanvasDifficulty");
        this.CanvasDifficulty2 = GameObject.Find("CanvasDifficulty2");
        this.CanvasDifficulty2.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {

    }

    public void OnclickDiffucul()
    {
        this.CanvasDifficulty.SetActive(false);
        this.CanvasDifficulty2.SetActive(true);
    }
}
