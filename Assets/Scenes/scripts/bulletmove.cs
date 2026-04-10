using System.Collections;
using System.Collections.Generic;
using Unity.Mathematics;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

public class bulletmove : MonoBehaviour
{
    public float Speed=3;
    public enum bullet
    {
        无,
        抛物线,
        直线,
        正弦
    }
    public bullet 当前子弹类型=bullet.无;
    public Rigidbody2D bullet1;
    float sv=0;
    Vector3 pos;
    public Transform baozha;
    // Start is called before the first frame update
    void Start()
    {
        pos = transform.position;
        bullet1 = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        switch (当前子弹类型)
        {
            case bullet.直线:
                transform.position += new Vector3(Time.deltaTime * Speed, 0, 0);
                break;
            case bullet.正弦:
                float x = transform.position.x - pos.x;
               transform.position += new Vector3(Time.deltaTime * Speed, 0.01f * Mathf.Sin((x)), 0);

                break;
            case bullet.抛物线:
                if (sv == 0)
                {
                    Vector3 chusudu = new Vector3(5 * Speed, 10, 0);
                    bullet1.velocity = chusudu;
                    sv++;
                }
                if (transform.rotation.z > -180f && transform.position.y >= 1)
                {
                    transform.Rotate(0, 0, -100f * Time.deltaTime);
                }
                    break;
        }

        if (transform.position.x > 80||transform.position.x<-50)
        {
            Destroy(gameObject);
        }
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        
        Destroy(gameObject);
        if (baozha)
        {
            Instantiate(baozha, transform.position, Quaternion.identity);
        }
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        Destroy(gameObject);
        if (baozha)
        {
            Instantiate(baozha, transform.position, Quaternion.identity);
        }
    }
}
