using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class conte : MonoBehaviour
{
    private GameObject _start;
    private GameObject _stop;
    // Start is called before the first frame update
    void Start()
    {
        _start.gameObject.tag = "start";
        _stop.gameObject.tag = "stop";
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void onclic()
    {
        _stop.SetActive(false);
        _start.SetActive(true);
        
    }
}
