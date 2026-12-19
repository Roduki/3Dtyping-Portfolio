using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Yomi : MonoBehaviour
{
    public static bool yomikata = true;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void yomiOnOff()
    {
        if (yomikata == false)
        {
            yomikata = true;
        }
        else if (yomikata == true)
        {
            yomikata = false;
        }
    }

    public static bool Getyomikata()
    {
        return yomikata;
    }
}
