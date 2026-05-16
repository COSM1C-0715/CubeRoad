using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class idou2 : MonoBehaviour
{
    public int _st2; //_st2=1-止まる
                     //_st2=2-動く

    public float speed2; //スピード

    // Start is called before the first frame update
    void Start()
    {
        _st2 = 2; 
    }

    // Update is called once per frame
    void FixedUpdate() //動かす
    {
        if (_st2 == 1)
        {

        }
        else
        {
            this.transform.Translate(0, 0, speed2 / 50);
        }
    }
}
