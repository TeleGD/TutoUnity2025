using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ennemi : MonoBehaviour
{
    private Vector2 spawn;

    private Transform player;

    public float movespeed;

    public float maxdisttospawn;

    public float detectrange;

    private bool chase;
    void Start()
    {
        spawn = transform.position;
        player = GameObject.Find("Joueur").transform;
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        if(Vector2.Distance(spawn, transform.position) > maxdisttospawn)
        {
            chase = false;
        }

        else if(Vector2.Distance(player.position,transform.position)<detectrange)
        {
            chase = true;
        }

        if(chase)
        {
            if (transform.position.x > player.position.x)
            {
                GetComponent<Rigidbody2D>().velocity = new Vector2(-movespeed, GetComponent<Rigidbody2D>().velocity.y);
            }
            else
            {
                GetComponent<Rigidbody2D>().velocity = new Vector2(movespeed, GetComponent<Rigidbody2D>().velocity.y);
            }
        }
        else
        {
            if (transform.position.x > spawn.x)
            {
                GetComponent<Rigidbody2D>().velocity = new Vector2(-movespeed, GetComponent<Rigidbody2D>().velocity.y);
            }
            else
            {
                GetComponent<Rigidbody2D>().velocity = new Vector2(movespeed, GetComponent<Rigidbody2D>().velocity.y);
            }
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if(collision.transform.tag=="joueur")
        {
            collision.transform.position = collision.transform.GetComponent<movement>().spawn;
            collision.transform.GetComponent<movement>().hp--;
        }
    }
}
