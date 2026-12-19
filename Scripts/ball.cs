using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ball : MonoBehaviour
{
    public Rigidbody Sphere;
    public GameDirector Gamedirector;

   GameObject Difficul;

    public Material Sphere1;
    public Material Sphere2;

    public string Difficulty2 = "";

    public Vector3 force;

    public GameObject particleObject;

    // Start is called before the first frame update
    void Start()
    {
        this.Sphere = this.GetComponent<Rigidbody>();
        Gamedirector = GameObject.Find("GameDirector").GetComponent<GameDirector>();
        this.Difficul = GameObject.Find("Difficul");


    }

    // Update is called once per frame
    void Update()
    {
        this.Difficul.GetComponent<Text>().text = "難易度:"+Difficulty2;
        if (Gamedirector.start == 1)
        {
            if (Difficulty2 == "easy")
            {
                force = new Vector3(0.0f, -6.0f, -22.5f);
            }

            if (Difficulty2 == "normal")
            {
                force = new Vector3(0.0f, -12.0f, -45.0f);
            }
            if (Difficulty2 == "difficult")
            {
                force = new Vector3(0.0f, -24.0f, -90.0f);
            }
            if (Difficulty2 == "oni")
            {
                force = new Vector3(0.0f, -48.0f, -180.0f);
            }
            if (Difficulty2 == "gekioni")
            {
                force = new Vector3(0.0f, -96.0f, -360.0f);
            }
            Sphere.AddForce(force);
        }

        Difficulty2 = Button.GetScore();
    }


    public void copySuccess()
    {
        Instantiate(particleObject, Sphere.transform.position, Quaternion.identity);
        var newSpere = Instantiate(this.Sphere, new Vector3(0, 249, 1000), Quaternion.identity);
        Destroy(this.Sphere.gameObject);
        this.Sphere = newSpere;
        
    }

    public void copyFailure()
    {
        var newSpere = Instantiate(this.Sphere, new Vector3(0, 249, 1000), Quaternion.identity);
        Destroy(this.Sphere.gameObject);
        this.Sphere = newSpere;

    }

    public void TexturesChange()
    {
        this.Sphere.GetComponent<MeshRenderer>().material = Sphere2;
    }

    public void TextuersReset()
    {
        this.Sphere.GetComponent<MeshRenderer>().material = Sphere1;
    }

    public void Destory()
    {
        Destroy(this.Sphere.gameObject);
    }
}
