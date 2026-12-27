using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Pointer : MonoBehaviour
{
    public float tem = 50f;
    public float x = 5.5f;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        tem = PlayerPrefs.GetFloat("tem");
        x = 10f + (tem - 50f) / 20f;
        transform.position = new Vector2(x, 6.75f);
    }
}
