using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class closes2 : MonoBehaviour
{
    [SerializeField]
    GameObject _sou;
    [SerializeField]
    GameObject _pose;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void onclic()
    {
        _pose.SetActive(true);
        _sou.SetActive(false);
    }
}
