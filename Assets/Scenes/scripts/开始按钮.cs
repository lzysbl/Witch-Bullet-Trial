using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class 开始按钮 : MonoBehaviour
{
    // Start is called before the first frame update
    public AudioSource start1;
    public int 场景=0;
    void Start()
    {
    }

    // Update is called once per frame
    public void kaishi()
    {
        start1.Play();
        StartCoroutine(costart());
    }
    //协程
    IEnumerator costart()
    {
        GameObject butt = GameObject.Find("开始按钮");
        for (int i = 0; i < 6; i++)
        {
            butt.SetActive(!butt.activeInHierarchy);
            yield return new WaitForSeconds(0.3f);
        }//开始
        SceneManager.LoadScene(场景);
    }
}

