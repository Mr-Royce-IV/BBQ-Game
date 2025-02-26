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
    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void FixedUpdate()
    {
        
         //#Alternate player control
        float x = Input.GetAxisRaw("Horizontal");
        float z = Input.GetAxisRaw("Vertical");
        

        moveDirection = new Vector3(x, 0, z);
        transform.Translate(moveDirection * Time.fixedDeltaTime * speed);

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
}
