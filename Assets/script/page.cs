using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class page : MonoBehaviour
{
    [SerializeField]
    GameObject _1p;
    [SerializeField]
    GameObject _2p;
    [SerializeField]
    GameObject next;
    [SerializeField]
    GameObject back;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void _next()
    {
        _1p.SetActive(false);
        _2p.SetActive(true);
        next.SetActive(false);
        back.SetActive(true);
    }
}
