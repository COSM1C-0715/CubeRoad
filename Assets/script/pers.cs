using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class pers : MonoBehaviour
{
    private Vector3 lastMousePosition;
    private Vector3 newAngle = new Vector3(0, 0, 0);
    public int x_rotate;
    public int y_rotate;
    public int x_reverce;
    public int y_reverce;

    void Start()
    {
        newAngle = this.transform.localEulerAngles;
        lastMousePosition = Input.mousePosition;
    }

    void Update()
    {
        if (Input.GetMouseButton(1))
        {
            newAngle.y += (Input.mousePosition.x - lastMousePosition.x) * y_rotate * x_reverce;
            newAngle.x -= (Input.mousePosition.y - lastMousePosition.y) * x_rotate * y_reverce;
            this.gameObject.transform.localEulerAngles = newAngle;
            lastMousePosition = Input.mousePosition;
        }
    }
}
