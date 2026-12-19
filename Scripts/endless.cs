using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class endless : MonoBehaviour
{
    public static bool Endless = false;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void ToggleCheck3()
    {
        if (Endless == false)
        {
            Endless = true;
        }
        else if (Endless == true)
        {
            Endless = false;
        }
    }

    public static bool GetModeEndless()
    {
        return Endless;
    }
}
