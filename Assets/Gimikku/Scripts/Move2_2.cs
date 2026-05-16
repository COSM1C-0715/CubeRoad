using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class Move2_2 : MonoBehaviour, IPointerClickHandler
{
    private float _time2; //停止時間

    public int _Barige2; //_Barige2=1-バリケード使用不可
                         //_Barige2=2-バリケード使用可

    // Start is called before the first frame update
    void Start()
    {
        _Barige2 = 1; //バリケード使用不可

        Move move; //呼ぶスクリプトにあだなつける
        GameObject obj = GameObject.Find("densha"); //denshaっていうオブジェクトを探す
        move = obj.GetComponent<Move>(); //付いているスクリプトを取得
        _time2 = move._time; //_time2にmoveの_timeの数を代入
    }

    public void OnPointerClick(PointerEventData eventData) //クリックしたとき
    {
        if (_Barige2 == 1) //バリケード使用不可の場合
        {

        }
        else //バリケード使用可の場合
        {
            idou2 idou2 = GetComponent<idou2>(); //idou2スクリプトを取得
            idou2._st2 = 1; //idouスクリプトの_stを1にする
            Invoke("ugokidasu", _time2); //_time秒後にugokidasuを実行

            Move move; //呼ぶスクリプトにあだなつける
            GameObject obj = GameObject.Find("densha"); //denshaっていうオブジェクトを探す
            move = obj.GetComponent<Move>(); //付いているスクリプトを取得
            move._Barige = 1;
        }
    }

    void ugokidasu()
    {
        _Barige2 = 1; //バリケード使用不可
        idou2 idou2 = GetComponent<idou2>(); //idou2スクリプトを取得
        idou2._st2 = 2;　//idou2スクリプトの_st2を1にする
    }
}
