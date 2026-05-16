using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class cont2 : MonoBehaviour
{
    [SerializeField]
    GameObject _pose;
    [SerializeField]
    GameObject _con;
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
        _pose.SetActive(false);
        _con.SetActive(true);
        Time.timeScale = 1f;
        _cube.SetActive(true);
        _tra.SetActive(true);
        _mcamera.SetActive(true);
        _pcamera.SetActive(false);
    }
}
