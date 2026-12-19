using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class bgmOnOff : MonoBehaviour
{

    public static bool bgm0 = true;

    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }

    public void bgm()
    {
        if (bgm0 == false)
        {
            bgm0 = true;
        }
        else if (bgm0 == true)
        {
            bgm0 = false;
        }
    }

    public static bool Getbgm()
    {
        return bgm0;
    }
}
