using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace ClearSky
{
    public class SimplePlayerController : MonoBehaviour
    {
        public float movePower = 0.001f;
        public float jumpPower = 8f; //Set Gravity Scale in Rigidbody2D Component to 5
        private Rigidbody2D rb;
        private Animator anim;
        Vector3 movement;
        bool isJumping = false;
        private bool alive = true;
        public float hp = 5;
        public Transform bullet1,bullet2,bullet3,mofadun;
        float fire1cd = 2.5f;
        float fire2cd = 3.0f;
        float fire3cd = 3.5f;
        float lastfiretime1=-2.5f;
        float lastfiretime2=-3.0f;
        float lastfiretime3=-3.5f;
        float mofaduncd = 4f;
        float mofadunlasttime = -4f;
        Vector3 pos;
        float borderright = 7.6f;
        float borderleft = -8.2f;
        public Text cd;
        public Text gamecol;
        public Button again;
        public float[] cddumiao=new float[4];
        List<GameObject> playerhp = new List<GameObject>();
        //音效
        public AudioSource shoot1;
        public AudioSource shoot2;
        public AudioSource shoot3;
        public AudioSource thejump;
        public Transform guaiwu;
        // Start is called before the first frame update
        void Start()
        {
            mofadun.gameObject.SetActive(false);
            rb = GetComponent<Rigidbody2D>();
            anim = GetComponent<Animator>();
            again.gameObject.SetActive(false);
            playerhp.Add(GameObject.Find("hp0"));
            playerhp.Add(GameObject.Find("hp1"));
            playerhp.Add(GameObject.Find("hp2"));
            playerhp.Add(GameObject.Find("hp3"));
            playerhp.Add(GameObject.Find("hp4"));
        }

        void Update()
        {
            if (alive)
            {
                if(guaiwu == null)
                {
                    hp += 10;
                }
                if (hp <= 0)
                {
                    Die();
                }
                Attack1();
                Jump();
                Run();
                dumiao();
                cd.text = $"{cddumiao[0].ToString("f2")}            {cddumiao[1].ToString("f2")}             {cddumiao[2].ToString("f2")}           {cddumiao[3].ToString("f2")}";
            } 
            pos = transform.position;
        }
        private void OnCollisionEnter2D(Collision2D collision)
        {
            anim.SetBool("isJump", false);
            Debug.Log("踩到了");
        }
        void dumiao()
        {
            cddumiao[0] = fire1cd - Time.time + lastfiretime1;
            cddumiao[1] = fire2cd - Time.time + lastfiretime2;
            cddumiao[2] = fire3cd - Time.time + lastfiretime3;
            cddumiao[3] = mofaduncd + mofadunlasttime - Time.time;
            for (int i=0;i<4;i++)
            {
                if (cddumiao[i] <= 0)
                {
                    cddumiao[i] = 0; 
                }
            }
        }
        void Run()
        {
            Vector3 moveVelocity = Vector3.zero;
            anim.SetBool("isRun", false);
            float h = Input.GetAxisRaw("Horizontal");

            if (h < 0)
            {
                transform.localEulerAngles = Vector3.up*180f;
                Vector3 pos0 = new Vector3(h*movePower*Time.deltaTime, 0, 0);
                transform.position += pos0; 
                if (!anim.GetBool("isJump"))
                    anim.SetBool("isRun", true);

            }
            if (h > 0)
            {
                transform.localEulerAngles = Vector3.zero;
                Vector3 vel = new Vector3(h * movePower*Time.deltaTime, 0, 0);
                
                if (!anim.GetBool("isJump"))
                    anim.SetBool("isRun", true);
                transform.position += vel;

            }
            if (transform.position.x <= borderleft)
            {
                transform.position = new Vector3(-8.2f, transform.position.y, transform.position.z);
            }
            if(transform.position.x >= borderright)
            {
                transform.position = new Vector3(7.6f, transform.position.y, transform.position.z);
            }
        }
        void Jump()
        {
            if ((Input.GetButtonDown("Jump") || Input.GetAxisRaw("Vertical") > 0)
            && !anim.GetBool("isJump"))
            {
                thejump.Play();
                isJumping = true;
                anim.SetBool("isJump", true);
            }
            if (!isJumping)
            {
                return;
            }

            rb.velocity = Vector2.zero;

            Vector2 jumpVelocity = new Vector2(0, jumpPower);
            rb.AddForce(jumpVelocity, ForceMode2D.Impulse);

            isJumping = false;
        }

        void Attack1()
        {
            if (Input.GetKeyDown(KeyCode.J)&&fire1cd+lastfiretime1<Time.time)
            {
                shoot1.Play();
                Vector3 pos3 = pos + new Vector3(0.3f, 2f, 0);
                lastfiretime1 = Time.time;
                Instantiate(bullet1, pos3, bullet1.transform.rotation);
                anim.SetTrigger("attack");
            }
            if (Input.GetKeyDown(KeyCode.K) && fire2cd + lastfiretime2 < Time.time)
            {
                shoot2.Play();
                Vector3 pos1 = pos + new Vector3(0.3f, 0f, 0);
                lastfiretime2 = Time.time;  
                Instantiate(bullet2,pos1,Quaternion.identity);
                anim.SetTrigger("attack");
            }
            if (Input.GetKeyDown(KeyCode.L) && fire3cd + lastfiretime3 < Time.time)
            {
                shoot3.Play();
                Vector3 pos3 = pos + new Vector3(0.3f, 2f, 0);
                lastfiretime3 = Time.time;
                Instantiate(bullet3,pos3,Quaternion.identity);
                anim.SetTrigger("attack");
            }
            if (Input.GetKeyDown(KeyCode.Q) && mofaduncd + mofadunlasttime < Time.time)
            {
                mofadunlasttime = Time.time;
                /*Vector3 pos3 = pos+new Vector3(0,1.1f,0);
                Instantiate(mofadun, pos3, Quaternion.identity);*/
                StartCoroutine(setmofadun());
                anim.SetTrigger("attack");
            }

        }
        IEnumerator setmofadun()
        {
            mofadun.gameObject.SetActive(true);
            yield return new WaitForSeconds(2f);
            mofadun.gameObject.SetActive(false);
        }
        private void OnTriggerEnter2D(Collider2D collision)
        {
                hp -= 1;
            switch (hp)
            {
                case 0:
                    playerhp[0].gameObject.SetActive(false);
                    break;
                case 1:
                    playerhp[1].gameObject.SetActive(false);
                    break ;
                case 2:
                    playerhp[2].gameObject.SetActive(false);
                    break;
                case 3:
                    playerhp[3].gameObject.SetActive(false);
                    break;
                case 4:
                    playerhp[4].gameObject.SetActive(false);
                    break;
            }
                anim.SetTrigger("hurt");
                Debug.Log("中弹了");
        }
        
        void Die()
        {
            if (hp<=0)
            {
                gamecol.text = "游戏结束";
                again.gameObject.SetActive(true);
                anim.SetTrigger("die");
                alive = false;
                Destroy(gameObject,1f);
            }
        }
     
    }
}