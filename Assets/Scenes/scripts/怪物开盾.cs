using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class 怪物开盾 : MonoBehaviour
{
    public Transform mofadun;
    // Start is called before the first frame update
    void Start()
    {
        mofadun.gameObject.SetActive(false);
        StartCoroutine(setmofadun());
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    IEnumerator setmofadun()
    {
        while (true) { 
          mofadun.gameObject.SetActive(true);
        yield return new WaitForSeconds(2f);
        mofadun.gameObject.SetActive(false);
        yield return new WaitForSeconds(4f);
         }
    }
}
