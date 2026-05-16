using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class sound : MonoBehaviour
{
    [SerializeField]
    GameObject _pose;
    [SerializeField]
    public GameObject _audio;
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
        _pose.gameObject.SetActive(true);
        _audio.gameObject.SetActive(false);

    }
}
