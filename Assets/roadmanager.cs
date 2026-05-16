using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class roadmanager : MonoBehaviour
{
    public float angle = 90f;

    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }

    public void Rotation()
    {
        transform.Rotate(Vector3.up, -angle);
        Debug.Log("ChangeAngle");
    }
}
