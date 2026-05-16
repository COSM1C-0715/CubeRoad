using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class tokeiManager : MonoBehaviour
{
    //残り使用回数
    public int _count; //時計残り使用回数
    //停止時間
    public float _time; //時計停止時間

    // Start is called before the first frame update
    void Start()
    {
        Text t = GameObject.Find("Canvas").transform.Find("item1").GetComponent<Text>(); //Canvasからテキストを探す　
        t.text = _count.ToString(); //textに残りカウントを表示
    }
    public void Change()
    {
        if (_count > 0) //アイテム残り使用回数が残っている場合
        {
            controll con = GetComponent<controll>(); //controllスクリプトを取得
            con._st = 1; //controllスクリプトの_stを1にする

            Invoke("ugokidasu", _time); //_time秒後にugokidasuを実行
            _count -= 1; //アイテム残り使用回数を-1
            Text t = GameObject.Find("Canvas").transform.Find("item1").GetComponent<Text>(); //Canvasからテキストを探す　
            t.text = _count.ToString(); //textに残りカウントを表示
        }
    }
    void ugokidasu()
    {
        controll con = GetComponent<controll>(); //controllスクリプトを取得
        con._st = 2; //controllスクリプトの_stを2にする
    }
}
