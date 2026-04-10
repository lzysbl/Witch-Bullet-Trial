using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static bulletmove;

public class zidanfashe : MonoBehaviour
{
    public AudioSource guaiwul;
    public float firecd = 1.5f;
    public Transform bullet;
    // Start is called before the first frame update
    void Start()
    {
        StartCoroutine(shoot2());
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    IEnumerator shoot2()
    {
        while (true)
        {
            guaiwul.Play();
            Vector3 pos3 = transform.position + new Vector3(0, 0.5f, 0);
            Instantiate(bullet, pos3, bullet.transform.rotation);
            yield return new WaitForSeconds(firecd);
        }
    }
}
