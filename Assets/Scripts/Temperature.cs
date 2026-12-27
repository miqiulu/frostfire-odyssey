using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Temperature : MonoBehaviour
{
    private float tem = 50f;
    private float maxTime = 6;
    private int updown;
    public int temperature = 50;


    // Start is called before the first frame update
    void Start()
    {
        
    }

    void OnTriggerStay2D(Collider2D other)
    {
        if (other.CompareTag("Hot")) updown = 1;
        else if (other.CompareTag("Cold")) updown = -1;
        else updown = 0;
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        tem +=  updown * 50 / 30 / maxTime;
        temperature = (int)tem;
        PlayerPrefs.SetInt("temperature", temperature);
        PlayerPrefs.SetFloat("tem", tem);
    }


}
