using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class closeoption : MonoBehaviour
{
    [SerializeField]
    GameObject _pose;
    [SerializeField]
    GameObject _close;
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
        _pose.gameObject.SetActive(true);
        _close.gameObject.SetActive(false);
    }
}
