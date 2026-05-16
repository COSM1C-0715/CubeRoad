using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class optionn : MonoBehaviour
{
    [SerializeField]
    GameObject menu;
    [SerializeField]
    GameObject option;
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
        menu.SetActive(false);
        option.SetActive(true);

    }
}
