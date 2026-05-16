using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class back : MonoBehaviour
{
    [SerializeField]
    GameObject _1p;
    [SerializeField]
    GameObject _2p;
    [SerializeField]
    GameObject _next;
    [SerializeField]
    GameObject _prev;

    public void baxk()
    {
        _next.SetActive(true);
        _prev.SetActive(false);
        _1p.SetActive(true);
        _2p.SetActive(false);
    }
}
