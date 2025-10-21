using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class FlagPoleText : MonoBehaviour
{
    private TextMeshProUGUI tmp;

    private void Start()
    {
        tmp = GetComponent<TextMeshProUGUI>();
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        if(GameObject.Find("FlagPole"))
        {
            if(GameObject.Find("FlagPole").GetComponent<FlagPole>().won)
            {
                tmp.text = "A winner is you !";
                Time.timeScale = 0f;
                transform.GetChild(0).gameObject.SetActive(true);
                transform.GetChild(1).gameObject.SetActive(true);
            }
            else
            {
                tmp.text = "";
                transform.GetChild(0).gameObject.SetActive(false);
                transform.GetChild(1).gameObject.SetActive(false);
            }
        }
        else
        {
            tmp.text = "";
        }
    }
}
