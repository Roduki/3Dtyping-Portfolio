using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Toggle : MonoBehaviour
{
    public ToggleRome ToggleRome;
    Slider SliderJP;

    public static bool SmartPhoneMode = false;
    public bool SmartPhoneModeRome3 = false;

    // Start is called before the first frame update
    void Start()
    {
        this.SliderJP = GetComponent<Slider>();
        this.ToggleRome = GameObject.Find("SliderRome").GetComponent<ToggleRome>();
    }

    // Update is called once per frame
    void Update()
    {
        SmartPhoneModeRome3 = ToggleRome.GetModeRome();
    }

    public void ToggleCheck()
    {
        if (SmartPhoneMode == false)
        {
            SmartPhoneMode = true;
            SmartPhoneModeRome3 = false;
            this.ToggleRome.SliderRomeOff();
        }
        else if (SmartPhoneMode == true)
        {
            SmartPhoneMode = false;
        }
    }

    public static bool GetMode()
    {
        return SmartPhoneMode;
    }

    public void SliderJpOff()
    {
        this.SliderJP.value = 0;
        Debug.Log("a");
    }
}
