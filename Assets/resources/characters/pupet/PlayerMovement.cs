using UnityEngine;
using System.Collections;

public class PlayerMovement : MonoBehaviour
{
    public float MaxSpeed = 40f;
    public float acceleration = 30f;

    private float CurrentSpeed;
    private Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {   
        if (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.A))
        {
            if (CurrentSpeed < MaxSpeed)
            {
                CurrentSpeed += acceleration * Time.deltaTime;
                if (CurrentSpeed > MaxSpeed)
                {
                    CurrentSpeed = MaxSpeed;
                }
            }


            float moveHorizontal = Input.GetAxis("Horizontal");
            float moveVertical = Input.GetAxis("Vertical");

            rb.position = rb.position +  new Vector3(moveHorizontal, 0.0f, moveVertical) * CurrentSpeed * Time.deltaTime;
        }
        else
        {
            CurrentSpeed -= acceleration * Time.deltaTime;
            if (CurrentSpeed < acceleration * Time.deltaTime)
            {
                CurrentSpeed = 0;
            }   
        }

    }
}