using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class exit : MonoBehaviour
{
    [SerializeField]
    GameObject _exit;
    [SerializeField]
    GameObject _back;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void exitbutton()
    {
        _exit.SetActive(true);
        _back.SetActive(false);
    }
    public void backbutton()
    {
        _back.SetActive(true);
        _exit.SetActive(false);
    }

    public void endgame()
    {
        Application.Quit();
    }
}
