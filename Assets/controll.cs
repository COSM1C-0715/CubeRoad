using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;

//using Unity.PlasticSCM.Editor.WebApi;
using UnityEngine;
using UnityEngine.UI;

public class controll : MonoBehaviour
{
    [SerializeField]
    GameObject _gameover;

    [SerializeField]
    GameObject _gameclear;
    Animator animator;

    gameover gameover;

    gameclear gameclear;
    public LayerMask groundLayer;        //地面レイヤー
    public float speed = 0.5f;
    bool isStop = false;
    bool move = true;
    bool move2 = true;
    public int _st;


    void Awake()
    {
        animator = GetComponent<Animator>();
    }
    void Start()
    {
        //キューブ表面に貼り付ける
        RaycastHit hit;
        if (Physics.Raycast(transform.position + transform.up, -transform.up, out hit, Mathf.Infinity, groundLayer))
        {
            transform.position = hit.point;
            _st = 2;
        }
    }

    void Update()
    {
        if (move == true && move2 == true && _st == 2)
        {
            if (isStop)
            {
                return;
            }
            //移動
            animator.Play("Take 001");
            Vector3 movVec = Vector3.forward;
            transform.Translate(movVec * speed * Time.deltaTime);
            Debug.Log(movVec);
            //地面判定
            bool onGround;
            RaycastHit hit;
            onGround = Physics.SphereCast(transform.position + transform.up, //始点
                                          0.5f,                              //球の半径
                                          -transform.up,                     //方向
                                          out hit,                           //衝突結果
                                          1.0f,                              //発射距離
                                          groundLayer);                      //マスクレイヤー

            if (onGround)
            {
                transform.rotation = Quaternion.FromToRotation(transform.up, hit.normal) * transform.rotation;
                transform.position = hit.point;                 //キューブ表面に貼り付ける
                if (gameObject.transform.parent != hit.transform)
                {
                    gameObject.transform.SetParent(hit.transform); //キューブを親にする
                }
            }
        }
        else
        {

        }


    }
    public void Stopmove()
    {
        isStop = true;
    }

    public void StartMove()
    {
        isStop = false;
    }
    public void Gameover()
    {
        Debug.Log("a");
        move = false;
        if (move == false)
        {
            _gameover.SetActive(true);
        }
        
    }

    public void Gameclear()
    {
        move2 = false;
        if (move2 == false)
        {
            _gameclear.SetActive(true);
        }
    }
}
