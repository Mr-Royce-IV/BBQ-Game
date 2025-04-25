using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ThirdPersonController : MonoBehaviour
{
    // Start is called before the first frame update
    /*
      public Vector3 leftMoveForce;
    public Vector3 rightMoveForce;
    public Vector3 jumpMoveForce;
    public Vector3 groundMoveForce;

    public bool canJump;
    public bool doubleJump;

    public GameObject leftprojectilePrefab;
    public GameObject rightprojectilePrefab;
    public int playerFacing;

    public Vector3 leftProjectileOffset;
    public Vector3 rightProjectileOffset;

     */
    public Vector3 leftMoveForce;
    public Vector3 rightMoveForce;
    public Vector3 forwardMoveForce;
    public Vector3 backwardMoveForce;

    public Vector3 moveDirection;
    public Vector3 jumpMoveForce;
    public Vector3 groundMoveForce;
    public bool canJump;
    public bool doubleJump;
    public float speed = 5.0f;

    /*
    public MovementState state;

    public enum MovementState
    {
        walking,
        sprinting,
        air,
    }
    */

    Rigidbody rb;

    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.freezeRotation = true;
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        // ground check
        //grounded = Physics.Raycast(transform.position, Vector3.down, playerHeight * 0.5f + 0.2f.whatIsGrounded);
        
         //#Alternate player control
        float x = Input.GetAxisRaw("Horizontal");
        float z = Input.GetAxisRaw("Vertical");
        

        moveDirection = new Vector3(x, 0, z);
        transform.Translate(moveDirection * Time.fixedDeltaTime * speed);

        //jump Key
        if (Input.GetKeyDown(KeyCode.Space))
        {
            if (canJump == true)
            {
                GetComponent<Rigidbody>().AddForce(jumpMoveForce);
            }

            else if (doubleJump == true)
            {
                doubleJump = false;
                GetComponent<Rigidbody>().AddForce(jumpMoveForce);
            }
        }

        //cfouch
        if (Input.GetKeyDown(KeyCode.LeftControl))
        {
            transform.localScale = new Vector3(transform.localScale.x, transform.localScale.y, transform.localScale.z);
            rb.AddForce(Vector3.down * 5f, ForceMode.Impulse); 
        }

        //spring
        if (Input.GetKey(KeyCode.LeftShift))
        {
            speed = 10.0f;

        }
        else {

            speed = 5.0f;

        }

        /*
        if (Input.GetKey(KeyCode.W))
        {
            if (canJump == true)

                GetComponent<Rigidbody>().AddForce(forwardMoveForce);
        }

        if (Input.GetKey(KeyCode.S))
        {
            GetComponent<Rigidbody>().AddForce(backwardMoveForce);
        }

        if (Input.GetKey(KeyCode.A))
        {
            GetComponent<Rigidbody>().AddForce(leftMoveForce);
        }

        if (Input.GetKey(KeyCode.D))
        {
            GetComponent<Rigidbody>().AddForce(rightMoveForce);
        }*/


    }

    /*
    private void StateHandler()
    {

        //Mode - Sprinting
        if (grounded && Input.GetKey(sprintKey))
        {
            state = MovementState.sprinting;
            moveSpeed = sprintSpeed;
        }

        //Mode - Walking
        else if (grounded) {

            state = MovementState.walking;
            moveSpeed = walkspeed;
        }

        //Mode - Air
        else {
            state = MovementState.air;
        }
    
    }
    */
}
