using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class guaiwu : MonoBehaviour
{
    public float hp = 1;
    public Transform bullet;
    public Transform baozha;
    int siwang = 0;
    public float firecd = 1.5f;
    public Text gamecol;
    public AudioSource guaiwul;
    public Button xiayiguan;
    public AudioSource shenli;
    List<GameObject> bosshps = new List<GameObject>();
    // Start is called before the first frame update
    void Start()
    {
        xiayiguan.gameObject.SetActive(false);
        StartCoroutine(shoot());
        bosshps.Add(GameObject.Find("bosshp9"));
        bosshps.Add(GameObject.Find("bosshp8"));
        bosshps.Add(GameObject.Find("bosshp7"));
        bosshps.Add(GameObject.Find("bosshp6"));
        bosshps.Add(GameObject.Find("bosshp5"));
        bosshps.Add(GameObject.Find("bosshp4"));
        bosshps.Add(GameObject.Find("bosshp3"));
        bosshps.Add(GameObject.Find("bosshp2"));
        bosshps.Add(GameObject.Find("bosshp1"));
        bosshps.Add(GameObject.Find("bosshp0"));
        if (GameObject.Find("bosshp19"))
        {
            bosshps.Add(GameObject.Find("bosshp19"));
            bosshps.Add(GameObject.Find("bosshp18"));
            bosshps.Add(GameObject.Find("bosshp17"));
            bosshps.Add(GameObject.Find("bosshp16"));
            bosshps.Add(GameObject.Find("bosshp15"));
            bosshps.Add(GameObject.Find("bosshp14"));
            bosshps.Add(GameObject.Find("bosshp13"));
            bosshps.Add(GameObject.Find("bosshp12"));
            bosshps.Add(GameObject.Find("bosshp11"));
            bosshps.Add(GameObject.Find("bosshp10"));
        }

    }

    // Update is called once per frame
    void Update()
    {
        if (hp <= 0&&siwang==0)
        {
            death();
            siwang++;
        }
    }
    IEnumerator shoot()
    {
        while (true)
        {
            guaiwul.Play();
            Vector3 pos3 = transform.position+new Vector3(0,0.5f,0);
            Instantiate(bullet, pos3, bullet.transform.rotation);
            yield return new WaitForSeconds(firecd);
        }
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        hp -= 1;
        switch (hp)
        {
            case 0:
                Destroy(bosshps[0]);
                break;
            case 1:
                Destroy(bosshps[1]);
                break;
            case 2:
                Destroy(bosshps[2]);
                break;
            case 3:
                Destroy(bosshps[3]);
                break;
            case 4:
                Destroy(bosshps[4]);
                break;
            case 5:
                Destroy(bosshps[5]);
                break;
            case 6:
                Destroy(bosshps[6]);
                break;
            case 7:
                Destroy(bosshps[7]);
                break;
            case 8:
                Destroy(bosshps[8]);
                break;
            case 9:
                Destroy(bosshps[9]);
                break;
            case 10:
                Destroy(bosshps[10]);
                break;
            case 11:
                Destroy(bosshps[11]);
                break;
            case 13:
                Destroy(bosshps[13]);
                break;
            case 14:
                Destroy(bosshps[14]);
                break;
            case 15:
                Destroy(bosshps[15]);
                break;
            case 16:
                Destroy(bosshps[16]);
                break;
            case 17:
                Destroy(bosshps[17]);
                break;
            case 18:
                Destroy(bosshps[18]);
                break;
            case 19:
                Destroy(bosshps[19]);
                break;
        }
        
    }
    IEnumerator color()
    {
        transform.GetComponent<Renderer>().material.color = Color.red;
        yield return new WaitForSeconds(0.5f);
        transform.GetComponent<Renderer>().material.color = Color.white;
    }

    void death()
    {
        shenli.Play();
        gamecol.text = "¹§Ï²¹ý¹Ø";
        xiayiguan.gameObject.SetActive(true);
       // StartCoroutine(baozha2()); 
        Instantiate(baozha, transform.position, Quaternion.identity);
        Destroy(gameObject);
    }
}
