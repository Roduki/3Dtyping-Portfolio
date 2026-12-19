using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SoundAmount : MonoBehaviour
{
    public static float SoundAmounts = 1.0F;
    Slider SoundSlider;
    GameObject SoundSliderText;

    // Start is called before the first frame update
    void Start()
    {
        this.SoundSlider = GetComponent<Slider>();
        this.SoundSliderText = GameObject.Find("SoundSliderText");
    }

    // Update is called once per frame
    void Update()
    {
        SoundAmounts = this.SoundSlider.value;
        float SoundAmounts3 = SoundAmounts * 100;
        this.SoundSliderText.GetComponent<Text>().text = "音量("+ SoundAmounts3.ToString("0.00") +"%)";
    }

    public static float GetSoundAmount()
    {
        return SoundAmounts;
    }
}
