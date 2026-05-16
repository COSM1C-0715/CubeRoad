using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class h2p : MonoBehaviour
{
    [SerializeField]
    GameObject _h2p;
    [SerializeField]
    GameObject _1p;
    [SerializeField]
    GameObject _2p;
    [SerializeField]
    GameObject _next;
    [SerializeField]
    GameObject _prev;
    [SerializeField]
    GameObject _close;
    [SerializeField]
    GameObject _menu;

    public void openhtp()
    {
        _h2p.SetActive(true);
        _1p.SetActive(true);
        _2p.SetActive(false);
        _next.SetActive(true);
        _prev.SetActive(false);
        _close.SetActive(true);
        _menu.SetActive(false);
    }
    public void closehtp()
    {
        _h2p.SetActive(false);
        _1p.SetActive(false);
        _2p.SetActive(false);
        _next.SetActive(false);
        _prev.SetActive(false);
        _close.SetActive(false);
        _menu.SetActive(true);
    }
}
