using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class sechange : MonoBehaviour
{
    private AudioSource _seas;
    // Start is called before the first frame update
    void Start()
    {
        _seas = GetComponent<AudioSource>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void soundslidervaluechenge(float newslidervalue)
    {
        _seas.volume = newslidervalue;
    }
}
