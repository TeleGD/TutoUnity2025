using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class Lifetext : MonoBehaviour
{

    private TextMeshProUGUI tmp;

    private int lives;

    private void Start()
    {
        tmp = GetComponent<TextMeshProUGUI>();
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        lives = GameObject.Find("Joueur").GetComponent<movement>().hp;
        tmp.text = lives + " Lives";
    }
}
