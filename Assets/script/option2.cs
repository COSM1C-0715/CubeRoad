using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class option2 : MonoBehaviour
{
    [SerializeField]
    GameObject _pose;
    [SerializeField]
    GameObject _set;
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
        _pose.SetActive(false);
        _set.SetActive(true);
        Time.timeScale = 0f;
    }
}
