using UnityEngine;
using UnityEngine.InputSystem;



public class PlayerMovement : MonoBehaviour
{
    public float walkSpeed = 5f;
    public float runSpeed = 10f;
    public float jumpForce = 5f;

    private Rigidbody rb;
    private Vector3 movement;
    private float currentSpeed;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Update()//Update() Unity tarafýndan oyun çalýþýrken her frame çaðrýlýr.
    {

        if (Keyboard.current == null)
        {
            Debug.Log("Klavye bulunamadi!");
        }
        else if (Keyboard.current.wKey.wasPressedThisFrame)
        {
            Debug.Log("W tusuna basildi!");
        }


        float horizontal = 0f;
        float vertical = 0f;

        if (Keyboard.current.aKey.isPressed)
            horizontal = -1f;

        if (Keyboard.current.dKey.isPressed)
            horizontal = 1f;

        if (Keyboard.current.wKey.isPressed)
            vertical = 1f;

        if (Keyboard.current.sKey.isPressed)
            vertical = -1f;



        if (Keyboard.current.leftShiftKey.isPressed)
        {
            currentSpeed = runSpeed;
        }
        else
        {
            currentSpeed = walkSpeed;
        }

        movement = new Vector3(horizontal, 0f, vertical);

        movement = movement.normalized;


    }



    void FixedUpdate()
    {
        rb.MovePosition(
            rb.position + movement * currentSpeed * Time.fixedDeltaTime
        );
    }



}