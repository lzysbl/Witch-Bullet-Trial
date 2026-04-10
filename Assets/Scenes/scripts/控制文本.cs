using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class 控制文本 : MonoBehaviour
{
    public Text shuoming;
    private void Start()
    {
        shuoming.gameObject.SetActive(false);
    }
    // Start is called before the first frame update
    public void 文本()
    {
        if (shuoming.gameObject.activeSelf==true)
        {
            shuoming.gameObject.SetActive(false);
        }
        else
        {
            shuoming.gameObject.SetActive(true);
        }
    }
}
