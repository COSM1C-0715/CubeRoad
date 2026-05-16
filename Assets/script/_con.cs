using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class _con : MonoBehaviour
{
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
        _play.gameObject.SetActive(true);
        _pose.gameObject.SetActive(false);
        Time.timeScale = 1f;
        _cube.gameObject.SetActive(true);
        _tra.gameObject.SetActive(true);
        _mcamera.gameObject.SetActive(true);
        _pcamera.gameObject.SetActive(false);
    }
}
