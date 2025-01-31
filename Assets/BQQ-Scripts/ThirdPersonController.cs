using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ThirdPersonController : MonoBehaviour
{
    // Start is called before the first frame update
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
        float x = Input.GetAxisRaw("Horizontal");
        float z = Input.GetAxisRaw("Vertical");

        moveDirection = new Vector3(x, 0, z);
        transform.Translate(moveDirection * Time.fixedDeltaTime * speed);

        if (Input.GetKey(KeyCode.Space))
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

    }
}
