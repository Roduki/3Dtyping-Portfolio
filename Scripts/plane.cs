using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class plane : MonoBehaviour
{
    public GameDirector Gamedirector;
    public GameObject Plane;
    // Start is called before the first frame update
    void Start()
    {
        Plane = GameObject.Find("Plane");
        GameObject director = GameObject.Find("GameDirector");
        Gamedirector = director.GetComponent<GameDirector>();
    }
    // Update is called once per frame
    void Update()
    {
    }
    void OnCollisionEnter(Collision collision)
    {
        Gamedirector.tekiitemF();
    }
}
