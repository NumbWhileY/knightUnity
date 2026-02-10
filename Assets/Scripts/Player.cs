using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player : MonoBehaviour
{
    private Rigidbody2D rb;
    public static Player Instance {  get; private set; }
    [SerializeField] private float movingSpeed = 5f;

    private float minMovingSpeed = 0.1f;
    private bool isRunning = false;


    private void Awake()
    {
        Instance = this;
        rb = GetComponent<Rigidbody2D>();
    }

    // Method definition
   

    private void FixedUpdate()
    {
        HandleMovement();
    }

    
    private void HandleMovement()
    {
        Vector2 vector = GameInput.Instance.GetMovementVector();

        vector = vector.normalized;
        rb.MovePosition(rb.position + vector * movingSpeed * Time.fixedDeltaTime);


        if (Mathf.Abs(vector.x) > minMovingSpeed || Mathf.Abs(vector.y) > minMovingSpeed)
        {
            isRunning = true;
        }
        else
        {
            isRunning= false;
        }
    }


    public bool IsRunning()
    {
        return isRunning;
    }

    public Vector3 GetPlayerScreenPosition()
    {
        Vector3 playerScreenPosition = Camera.main.WorldToScreenPoint(transform.position);
        return playerScreenPosition;
    }

}