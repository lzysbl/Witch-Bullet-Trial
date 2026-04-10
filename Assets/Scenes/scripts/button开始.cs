using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class button开始 : MonoBehaviour
{
    public int 场景=0;
    // Start is called before the first frame update
    public void Youxikaishi()
    {
        SceneManager.LoadScene(场景);
    }
}
