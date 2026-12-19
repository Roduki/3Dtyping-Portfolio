using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Restart : MonoBehaviour
{
    public GameDirector Gamedirector;
    // Start is called before the first frame update
    void Start()
    {
        Gamedirector = GameObject.Find("GameDirector").GetComponent<GameDirector>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void RestartClick()
    {
        Gamedirector.start = 0;
        SceneManager.LoadScene("TitleScene");
    }
}
