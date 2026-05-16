using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class changesoundvolume : MonoBehaviour
{
    private AudioSource _as;
    // Start is called before the first frame update
    void Start()
    {
        _as = GetComponent<AudioSource>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void soundslidervaluechange(float newslidervalue)
    {
        _as.volume = newslidervalue;
    }
}
