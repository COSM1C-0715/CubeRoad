using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class pose2 : MonoBehaviour
{
    [SerializeField]
    GameObject _text;
    [SerializeField]
    GameObject _text2;
    [SerializeField]
    GameObject _play;
    [SerializeField]
    GameObject _pose;
    [SerializeField]
    GameObject _cube;
    [SerializeField]
    GameObject _tra;
    [SerializeField]
    GameObject _mcamera;
    [SerializeField]
    GameObject _pcamera;


    void Awake()
    {

    }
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
        _text2.SetActive(false);
        _text.SetActive(false);
        _play.SetActive(false);
        _pose.SetActive(true);
        Time.timeScale = 0f;
        _cube.SetActive(false);
        _tra.SetActive(false);
        _mcamera.SetActive(false);
        _pcamera.SetActive(true);
    }
}
