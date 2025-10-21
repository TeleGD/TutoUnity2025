using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class koopascript : MonoBehaviour
{
    public int direction; // 1 ou -1

    public float speed;

    public int Iframes;

    private void FixedUpdate()
    {
        if(Iframes > 0)
        {
            Iframes--;
        }

        GetComponent<Rigidbody2D>().velocity = new Vector2 (speed*direction, GetComponent<Rigidbody2D>().velocity.y);

    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.transform.tag == "joueur")
        {
            if(Iframes==0)
            {
                Debug.Log("hitbyshell");
                collision.transform.position = collision.transform.GetComponent<movement>().spawn;
                collision.transform.GetComponent<movement>().hp--;
                Iframes = 30;
            }
            
        }

        if (collision.transform.tag == "ennemi" || collision.transform.tag == "koopa" || collision.transform.tag == "koopashell")
        {
            Destroy(collision.gameObject);
        }
    }

}
