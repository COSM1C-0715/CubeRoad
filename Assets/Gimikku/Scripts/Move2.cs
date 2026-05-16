using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Move2 : MonoBehaviour
{
    //残り使用回数
    public int _count; //残り使用回数
    //停止時間
    public float _time; //停止時間

    // Start is called before the first frame update
    void Start()
    {
        Text t = GameObject.Find("Canvas").transform.Find("Timer_zanText").GetComponent<Text>(); //Canvasからテキストを探す　
        t.text = _count.ToString(); //textに残りカウントを表示
    }
    public void Change() 
    {
        if (_count>0) //アイテム残り使用回数が残っている場合
        {
            idou idou = GetComponent<idou>(); //idouスクリプトを取得
            idou._st = 1; //idouスクリプトの_stを1にする

            idou2 idou2; //呼ぶスクリプトにあだなつける
            GameObject obj = GameObject.Find("densha (1)"); //densha (1)っていうオブジェクトを探す
            idou2 = obj.GetComponent<idou2>(); //付いているスクリプトを取得
            idou2._st2 = 1; //idou2スクリプトの_st2を1にする
            Invoke("ugokidasu", _time); //_time秒後にugokidasuを実行
            _count -= 1; //アイテム残り使用回数を-1
            Text t = GameObject.Find("Canvas").transform.Find("Timer_zanText").GetComponent<Text>(); //Canvasからテキストを探す　
            t.text = _count.ToString(); //textに残りカウントを表示
        }
    }
    void ugokidasu()
    {
        idou idou = GetComponent<idou>(); //idouスクリプトを取得
        idou._st = 2; //idouスクリプトの_stを1にする

        idou2 idou2; //呼ぶスクリプトにあだなつける
        GameObject obj = GameObject.Find("densha (1)"); //densha (1)っていうオブジェクトを探す
        idou2 = obj.GetComponent<idou2>(); //付いているスクリプトを取得
        idou2._st2 = 2; //idou2スクリプトの_st2を2にする
    }
}