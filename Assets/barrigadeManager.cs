using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class Barigedo : MonoBehaviour, IPointerClickHandler
{
    public int _count; //バリケード残り使用回数

    public float _time; //バリケード停止時間

    public int _Barige; //_Barige=1-バリケード使用不可
                        //_Barige=2-バリケード使用可

    // Start is called before the first frame update
    void Start()
    {
        Text t = GameObject.Find("Canvas").transform.Find("item2").GetComponent<Text>(); //Canvasからテキストを探す　
        t.text = _count.ToString(); //textに残りカウントを表示
        _Barige = 1; //バリケード使用不可
    }

    public void OnPointerClick(PointerEventData eventData) //クリックしたとき
    {
        if (_Barige == 1) //バリケード使用不可の場合
        {

        }
        else //バリケード使用可の場合
        {
            controll con = GetComponent<controll>(); //controllスクリプトを取得
            con._st = 1; //controllスクリプトの_stを1にする
            Invoke("ugokidasu", _time); //_time秒後にugokidasuを実行

            Text t = GameObject.Find("Canvas").transform.Find("item2").GetComponent<Text>();　//Canvasからテキストを探す　
            t.text = _count.ToString();　//textに残りカウントを表示

        }
    }

    public void Change()
    {
        if (_count > 0) //アイテム残り使用回数が残っている場合
        {
            _Barige = 2; //バリケード使用可
            _count -= 1; //アイテム残り使用回数を-1
        }
    }


    void ugokidasu()
    {
        _Barige = 1; //バリケード使用不可
        controll con = GetComponent<controll>(); //controllスクリプトを取得
        con._st = 2; //controllスクリプトの_stを2にする
    }
}
