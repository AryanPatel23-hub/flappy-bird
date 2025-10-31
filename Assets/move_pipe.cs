using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class move_pipe : MonoBehaviour
{
    public float movespeed = 5f;
    public float deadzone = -12;

    void Start()
    {
        
    }

    void Update()
    {
        if (transform.position.x < deadzone)
        {
            Destroy(gameObject);
        }
         transform.position = transform.position + (Vector3.left * movespeed)* Time.deltaTime;
    }
}