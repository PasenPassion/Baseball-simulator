using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Rendering.Universal;

public class Player : MonoBehaviour
{
    Transform attackCircle;
    //Transform HighLightCircle;
    public GameObject ball;
    public GameStart game;
    float Hsize;
    float Asize;
    public bool IsHighLight;
    public bool IsWinCircle;
    public GameObject GlobalLight;
    public GameObject PointLight;
    //Vector3 camOri;
    //int n;
    // Start is called before the first frame update
    private void Awake()
    {
        //n = 0;
        IsHighLight = false;
        IsWinCircle = false;
        attackCircle = transform.Find("attack");
        Hsize= PointLight.GetComponent<Light2D>().pointLightOuterRadius;
        Asize = attackCircle.GetComponent<Renderer>().bounds.extents.x;
    }
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if ((ball==null))
        {
            ball=game.ball;
        }
        if (ball != null)
        {

            var ballScr = ball.GetComponent<Ball>();
            if (ballScr.IsAttack)
            {
                RaycastHit2D h_hit;
                //h_hit = Physics2D.Raycast(transform.position, -ballScr.moveDir, Hsize + 0.1f,
                //    LayerMask.GetMask("ball"));
                h_hit = Physics2D.Raycast(ball.transform.position, ballScr.moveDir, Hsize + 0.1f,
                    LayerMask.GetMask("Player"));
                if (h_hit)
                {
                    IsHighLight = true;

                    RaycastHit2D a_hit;
                    a_hit = Physics2D.Raycast(transform.position, -ballScr.moveDir, Asize + 0.01f,
                        LayerMask.GetMask("ball"));
                    //a_hit = Physics2D.Raycast(ball.transform.position, ballScr.moveDir,
                    //    ball.GetComponent<Renderer>().bounds.extents.x + 0.01f,
                    //    LayerMask.GetMask("Player"));
                    IsWinCircle = (!a_hit);

                    //RaycastHit2D m_hit;
                    ////a_hit = Physics2D.Raycast(transform.position, -ballScr.moveDir, Asize + 0.01f,
                    ////    LayerMask.GetMask("ball"));  
                    //m_hit = Physics2D.Raycast(ball.transform.position, ballScr.moveDir, Asize*0.6f,
                    //    LayerMask.GetMask("Player"));
                    if (a_hit)
                    {
                        //Debug.Log(game.pro);
                        if (!game.IsWinHit)
                        {
                            AudioManager.Instance.PlayMusic("end");
                            AudioManager.Instance.musicSource.GetComponent<AudioSource>().loop = false;
                            game.pro = GameStart.process.end;

                        }
                        else
                        {
                        }
                    }

                }
                else
                {
                    IsHighLight = false;
                    IsWinCircle = false;
                }


            }
            if (IsHighLight)
            {
                GlobalLight.GetComponent<Light2D>().intensity = 0.045f;
                PointLight.SetActive(true);
            }
            else
            {
                GlobalLight.GetComponent<Light2D>().intensity = 1;
                PointLight.SetActive(false);
            }
            //AnimatorStateInfo info = GetComponent<Animator>().GetCurrentAnimatorStateInfo(0);
            //if(info.IsName("hitIdle"))
            //{
            //    GetComponent<Animator>().SetBool("IsReturn", false);
            //}
        }
    }
    //private void OnCollisionEnter2D(Collision2D collision)
    //{
    //    //if(collision.collider.tag=="ball")
    //    //{

    //    //}
    //    if(game.IsWinHit)
    //    {

    //    }
    //    game.pro = GameStart.process.end;
    //    Debug.Log(1);
    //}
    public void winHit()
    {
        Camera cam = Camera.main;
        //camOri = cam.transform.position;
        cam.transform.DOShakePosition(0.03f, 1f, 10, 90);
                        AudioManager.Instance.PlaySfx("winHit");
        ball.SetActive(false);
        transform.Find("FireEmbers").GetComponent<ParticleSystem>().Play();
    }
    public void EndHit()
    {
        //Camera cam = Camera.main;
        //cam.transform.DOMove(camOri, 0.1f);
        ball.SetActive(true);
    }
}
