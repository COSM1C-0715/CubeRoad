using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class aaaaa : MonoBehaviour
{
    [SerializeField]
    GameObject start;
    [SerializeField]
    GameObject _mcamera;
    [SerializeField]
    GameObject _pcamera;
    [SerializeField]
    GameObject _image;
    // Start is called before the first frame update
    void Start()
    {
        Time.timeScale = 0f;
        _mcamera.SetActive(true);
        _pcamera.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        if(Input.GetMouseButtonDown(0))
        {
            Time.timeScale = 1f;
            start.SetActive(false);
            _image.SetActive(false);
        }
    }
}
