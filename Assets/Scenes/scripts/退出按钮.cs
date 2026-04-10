using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class 退出按钮 : MonoBehaviour
{
    // Start is called before the first frame update
    public void Quit()
    {
        Debug.Log("退出了");
        Application.Quit();
    }
}
