using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Jumps : MonoBehaviour
{

    private Rigidbody2D rb;

    private bool CanJump;

    public float jumpforce;

    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if(collision.transform.tag=="sol")
        {
            CanJump = true;
        }
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        if (Input.GetKey(KeyCode.Space) && CanJump)
        {

            rb.AddForce ( new Vector2(0, jumpforce));
            CanJump = false;

        }
    }
}
