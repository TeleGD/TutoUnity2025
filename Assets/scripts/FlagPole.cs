using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FlagPole : MonoBehaviour
{

    public bool won;


    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.transform.tag == "joueur")
        {
            won = true;
        }
    }
}
