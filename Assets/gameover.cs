using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class gameover : MonoBehaviour
{
    controll controll;

    AudioSource audioSource;

    public AudioClip _sound1;
    // Start is called before the first frame update
    void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.tag == "over")
        {
            audioSource.PlayOneShot(_sound1);
            controll.Gameover();
        }
    }
    




}
