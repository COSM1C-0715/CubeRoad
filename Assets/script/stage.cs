using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class stage : MonoBehaviour
{

    public void sta1()//ステージ1画面
    {
        SceneManager.LoadScene("stage1");
    }
    public void sta3()//ステージ3画面
    {
        SceneManager.LoadScene("stage3");
    }
    public void selectstage()//ステセレ画面
    {
        SceneManager.LoadScene("stageselect");
    }
    public void menu()//メニュー画面
    {
        SceneManager.LoadScene("load");
    }

    public void stage2t()
    {
        SceneManager.LoadScene("stage2 test");
    }
    
}
