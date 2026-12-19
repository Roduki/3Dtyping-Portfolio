using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ToggleRome : MonoBehaviour
{
    public Toggle ToggleJP;
    Slider SliderRome;

    public bool SmartPhoneMode3 = false;
    public static bool SmartPhoneModeRome = false;

    // Start is called before the first frame update
    void Start()
    {
        this.SliderRome = GetComponent<Slider>();
        this.ToggleJP = GameObject.Find("SliderJP").GetComponent<Toggle>();
    }

    // Update is called once per frame
    void Update()
    {
        SmartPhoneMode3 = Toggle.GetMode();
    }

    public void ToggleCheckRome()
    {
        if (SmartPhoneModeRome == false)
        {
            SmartPhoneModeRome = true;
            SmartPhoneMode3 = false;
            this.ToggleJP.SliderJpOff();
        }
        else if (SmartPhoneModeRome == true)
        {
            SmartPhoneModeRome = false;
        }
    }


    public void SliderRomeOff()
    {
        this.SliderRome.value = 0;
    }

    public static bool GetModeRome()
    {
        return SmartPhoneModeRome;
    }
}
