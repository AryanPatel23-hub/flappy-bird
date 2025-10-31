using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bird : MonoBehaviour
{
    public Rigidbody2D MYrigidbody2D;
    public float flepStrength = 5f;
    public logicscript logic;
    public bool birdisalive = true;

    void Start()
    {
        logic = GameObject.FindGameObjectWithTag("logic").GetComponent<logicscript>();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space) == true && birdisalive == true)
        {
            MYrigidbody2D.linearVelocity = Vector2.up * flepStrength;
        }
    }
    private void OnCollisionEnter2D(UnityEngine.Collision2D collision)
    {
        logic.Gameover();
        birdisalive = false;
    }
}
