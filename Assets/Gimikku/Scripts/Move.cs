using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class Move : MonoBehaviour, IPointerClickHandler
{
    public int _count; //残り使用回数

    public float _time; //停止時間

    public int _Barige; //_Barige=1-バリケード使用不可
                        //_Barige=2-バリケード使用可

    // Start is called before the first frame update
    void Start()
    {
        Text t = GameObject.Find("Canvas").transform.Find("Timer_zanText2").GetComponent<Text>(); //Canvasからテキストを探す　
        t.text = _count.ToString(); //textに残りカウントを表示
        _Barige = 1; //バリケード使用不可
    }

    public void OnPointerClick(PointerEventData eventData)　//クリックしたとき
    {
       
        if (_Barige == 1) //バリケード使用不可の場合
        {

        }
        else　//バリケード使用可の場合
        {
            idou idou = GetComponent<idou>();　//idouスクリプトを取得
            idou._st = 1; //idouスクリプトの_stを1にする
            Invoke("ugokidasu", _time); //_time秒後にugokidasuを実行

            Move2_2 move2_2; //呼ぶスクリプトにあだなつける
            GameObject obj = GameObject.Find("densha (1)"); //densha (1)っていうオブジェクトを探す
            move2_2 = obj.GetComponent<Move2_2>(); //Move2_2スクリプトを取得
            move2_2._Barige2 = 1; //Move2_2のバリケード使用不可
        }
    }

    public void Change()
    {
        if (_count > 0) //アイテム残り使用回数が残っている場合
        {
            _Barige = 2; //バリケード使用可
            _count -= 1; //アイテム残り使用回数を-1
            Text t = GameObject.Find("Canvas").transform.Find("Timer_zanText2").GetComponent<Text>();　//Canvasからテキストを探す　
            t.text = _count.ToString();　//textに残りカウントを表示

            Move2_2 move2_2; //呼ぶスクリプトにあだなつける
            GameObject obj = GameObject.Find("densha (1)"); //densha (1)っていうオブジェクトを探す
            move2_2 = obj.GetComponent<Move2_2>(); //付いているスクリプトを取得
            move2_2._Barige2 = 2;　//Move2_2のバリケード使用可
        }
    }

    void ugokidasu()
    {
        _Barige = 1;　//バリケード使用不可
        idou idou = GetComponent<idou>();　//idouスクリプトを取得
        idou._st = 2;　//idouスクリプトの_stを1にする
    }
}