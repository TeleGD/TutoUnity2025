using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class JumpHitbox : MonoBehaviour
{

    public GameObject shellprefab;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.transform.tag == "ennemi")
        {
            Destroy(collision.gameObject);
        }

        if(collision.transform.tag =="koopa")
        {
            Vector3 Pos = collision.transform.position;
            Destroy(collision.transform.gameObject);

            GameObject newshell = Instantiate(shellprefab, Pos ,  Quaternion.identity);
            if(Pos.x>transform.position.x)
            {
                newshell.GetComponent<koopascript>().direction = 1;
            }
            else
            {
                newshell.GetComponent<koopascript>().direction = -1;
            }
            newshell.GetComponent<koopascript>().Iframes = (int)(0.2f / Time.deltaTime);

            GetComponentInParent<Rigidbody2D>().AddForce(new Vector2(0, GetComponentInParent<Jumps>().jumpforce * 2 / 3));
            
        }

        if(collision.transform.tag == "koopashell")
        {
            
            if(collision.GetComponent<koopascript>().Iframes==0)
            {
                if (collision.GetComponent<koopascript>().direction == 0)
                {
                    if (collision.transform.position.x > transform.position.x)
                    {
                        collision.GetComponent<koopascript>().direction = 1;
                    }
                    else
                    {
                        collision.GetComponent<koopascript>().direction = -1;
                    }
                }
                else
                {
                    collision.GetComponent<koopascript>().direction = 0;
                }
            }
            
            GetComponentInParent<Rigidbody2D>().AddForce(new Vector2(0, GetComponentInParent<Jumps>().jumpforce * 2 / 3));
            collision.GetComponent<koopascript>().Iframes = (int)(0.2f / Time.deltaTime);
        }
    }
}
