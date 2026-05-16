using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class pose : MonoBehaviour
{
    [SerializeField]
    GameObject _pose;
    [SerializeField]
    GameObject _play;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void stop()
    {
        _pose.gameObject.SetActive(true);
        _play.gameObject.SetActive(false);
        Time.timeScale = 0f;
    }
}
