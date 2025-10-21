using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class movement : MonoBehaviour
{

    public int hp;

    public float speed;

    private Rigidbody2D rb;

    public Vector2 spawn;

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        Application.targetFrameRate = 60;
        spawn = transform.position;
    }

    // Update is called once per frame
    void FixedUpdate()
    {

        GetComponent<Animator>().SetFloat("speed", Mathf.Abs(GetComponent<Rigidbody2D>().velocity.x));

        if (transform.position.x<-8.4f)
        {
            transform.position = new Vector3(-8.4f,transform.position.y, transform.position.z);
        }

        if(Input.GetKey(KeyCode.D))
        {

            rb.velocity = new Vector2(speed, rb.velocity.y);
            
        }
        else if(Input.GetKey(KeyCode.A))
        {
            rb.velocity = new Vector2(-speed, rb.velocity.y);

        }
        else
        {
            if(rb.velocity.x>0.1f)
            {
                rb.velocity = new Vector2(rb.velocity.x - 0.2f, rb.velocity.y);
            }
            else if(rb.velocity.x < -0.1f)
            {
                rb.velocity = new Vector2(rb.velocity.x + 0.2f, rb.velocity.y);
            }
            else
            {
                rb.velocity = new Vector2(0f, rb.velocity.y);
            }
            
            
            //rb.velocity = new Vector2(0, rb.velocity.y);
        }


        flip();


    }

    private void flip()
    {
        if(rb.velocity.x>0f)
        {
            GetComponent<SpriteRenderer>().flipX = true;
        }
        else
        {
            GetComponent<SpriteRenderer>().flipX = false;
        }
    }

}
