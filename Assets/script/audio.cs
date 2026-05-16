using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class audio : MonoBehaviour
{
    [SerializeField]
    GameObject sound;
    [SerializeField]
    GameObject start;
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
        sound.SetActive(false);
        start.SetActive(true);
    }
}
