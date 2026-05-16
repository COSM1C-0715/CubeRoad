using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class idou : MonoBehaviour
{
    public int _st; //_st=1-止まる
                    //_st=2-動く

    public float speed; //スピード

    // Start is called before the first frame update
    void Start()
    {
        _st = 2; 
    }

    // Update is called once per frame
    void FixedUpdate() //動かす
    {
        if (_st == 1)
        {
            
        }
        else
        {
            this.transform.Translate(0, 0, speed / 50);
        }
    }
}
