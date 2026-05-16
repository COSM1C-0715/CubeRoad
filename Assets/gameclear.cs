using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class gameclear : MonoBehaviour
{
    controll controll;
    AudioSource audiosource;

    public AudioClip _sound1;
    // Start is called before the first frame update
    void Start()
    {
        audiosource = GetComponent<AudioSource>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.tag == "clear")
        {
            audiosource.PlayOneShot(_sound1);
            controll.Gameclear();
        }
    }
}
