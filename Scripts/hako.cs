using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class hako : MonoBehaviour
{
    Rigidbody Cube;

    // Start is called before the first frame update
    void Start()
    {
        this.Cube = GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.UpArrow))
        {
            this.Cube.AddForce(-10000.0f, 1000.0f, 10000.0f);
        }
    }
}
