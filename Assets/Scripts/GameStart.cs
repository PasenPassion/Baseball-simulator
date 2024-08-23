using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
using EasyTransition;
using TMPro;
using Unity.VisualScripting;
using UnityEngine.SocialPlatforms.Impl;
public static class Inherit
{
    //第几关
    //public static int Guanqia=1;
    //分数

    public static int score = 0;
    public static int Maxscore = 0;

}
public class GameStart : MonoBehaviour
{
    public enum process
    {
        shot,hit,end
    };
    public process pro;
    //锚点方向
    public Vector2 direction;
    //public GameObject wall;
    public GameObject maoPoint;
    public GameObject Player;
    public GameObject ball;
    public Animator animP;
    public GameObject failpanel;
    private GameObject Danmu;
    public GameObject DanMuMin;
    public GameObject DanMuMax;
    public GameObject target;
    public GameObject startPos;
    private bool IsHit;
    private bool IsFaceRight;
    public bool IsWinHit;
    bool oneHit;
    bool oneEnd;
    float OriginalSpeed;
    //成功击打次数
    int winHit;
    float BallSlowScale;
    float MaxSpeed;

    //public float scaleLevel;
    //第一关发射点的范围
    //private Vector2 shotMin;
    //private Vector2 shotMax;
    float t;
    string transitionID;
    bool Highlighted;
    bool IsHitTime;
    Camera cam;
    //场景切换
    EasyTransition.TransitionManager TransitionManager;

    private void Awake()
    {
        TransitionManager=GameObject.Find("Transition").GetComponent<EasyTransition.TransitionManager>();
        transitionID = "RectangleGrid";

        t = 0;
        cam=Camera.main;
                ball.GetComponent<Ball>().game = this;
        ball.SetActive(false);
        failpanel.SetActive(false);
        maoPoint.SetActive(false);
        IsHitTime = false;
        Highlighted = false;
        IsHit = false;
        IsFaceRight = false;
        IsWinHit=false;
        oneHit = false;
        oneEnd = true;
        winHit = 0;
        OriginalSpeed = 0;
        BallSlowScale = 0.2f;
        MaxSpeed = 30f;
        Player.GetComponent<Player>().game = this;
        pro = process.shot;
        direction = new();
        //shotMin = new Vector2(0, 0);
        //shotMax = new Vector2(0, 0);
        //scaleLevel = 0.8f;
        animP=Player.GetComponent<Animator>();
        //地图缩小
        //if(Inherit.Guanqia!=1)
        //{
        //    wall.transform.localScale *= Mathf.Pow(scaleLevel, Inherit.Guanqia - 1);
        //}
    }

    // Update is called once per frame
    void Update()
    {
        if(pro!=process.end)
        {
            t += Time.deltaTime;
            if (t > 2)
            {
                Danmu = Resources.Load<GameObject>("Prefabs/DanMu_" + UnityEngine.Random.Range(1, 4));
                Instantiate(Danmu);
                //玩家上方
                //float y=Player.transform.position.y+Player.GetComponent<Renderer>().bounds.extents.y+1f;
                var yMin = DanMuMin.transform.position.y;
                var yMax = DanMuMax.transform.position.y;
                Danmu.transform.position = new Vector3(10, Random.Range(yMin, yMax), 0);
                t = 0;
            }
        }
        
        if (pro==process.shot)
        {
            //if(ball==null)
            //{
            //    var ballpre = Resources.Load<GameObject>("Prefabs/ball");
            //    ballpre.GetComponent<Ball>().game = this;
            //    ball= Instantiate(ballpre);
            //}
            if(Input.GetMouseButton(0))
            {
                //if(Input.GetMouseButtonDown(0))
                //{
                //    AudioManager.Instance._musicSource.mute = false;
                //    AudioManager.Instance._PlaySameTimeMusic();
                //}
                maoPoint.SetActive(true);
                Vector3 pos= Camera.main.ScreenToWorldPoint(Input.mousePosition);
                pos.z = 0;
                maoPoint.transform.position = pos;
                float DirX=maoPoint.transform.position.x;
                if((DirX>Player.transform.position.x && !IsFaceRight) || 
                    (DirX <= Player.transform.position.x && IsFaceRight))
                {
                    IsFaceRight = !IsFaceRight;
                    Vector3 localscale = Player.transform.localScale;
                    localscale.x *= -1;
                    Player.transform.localScale = localscale;
                }
                animP.SetBool("WaitShot",true);

            }
            else if(Input.GetMouseButtonUp(0))
            {
                //if(AudioManager.Instance.SfxName("XuLi"))
                //{
                //    AudioManager.Instance.sfxSource.Pause();
                //    Debug.Log(1);
                //}
                    AudioManager.Instance._musicSource.Stop();
                pro= process.hit;
                maoPoint.SetActive(false);
                //animP.SetBool("WaitShot",false);
                AudioManager.Instance.PlaySfx("shot");
                animP.SetTrigger("IsShot");
                direction = maoPoint.transform.position - startPos.transform.position;
                ball.transform.position=startPos.transform.position;
                ball.SetActive(true);
                ball.GetComponent<Ball>().moveDir = direction;
            }
        }
        else if (pro==process.hit)
        {
                animP.SetBool("WaitHit", true);
            //松开鼠标左键击球
            //AnimatorStateInfo info = animP.GetCurrentAnimatorStateInfo(0);
            //if (info.IsName("hit"))
            //{
            //    animP.SetBool("WaitHit", false);
            //}
            //if (winHit < 4)
            //{
            if (Input.GetMouseButton(0))
                {
                //if (Input.GetMouseButtonDown(0))
                //{
                //    AudioManager.Instance._musicSource.mute = false;
                //    AudioManager.Instance._PlaySameTimeMusic();
                //}
                    maoPoint.SetActive(true);
                    Vector3 pos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
                    pos.z = 0;
                    maoPoint.transform.position = pos;
                    //根据锚点方向改变朝向
                    float DirX = maoPoint.transform.position.x;
                    if ((DirX > Player.transform.position.x && !IsFaceRight) ||
                        (DirX <= Player.transform.position.x && IsFaceRight))
                    {
                        IsFaceRight = !IsFaceRight;
                        Vector3 localscale = Player.transform.localScale;
                        localscale.x *= -1;
                        Player.transform.localScale = localscale;
                    }
                }
            //空格击球
            else if (Input.GetMouseButtonUp(0))
            {
                maoPoint.SetActive(false);
                //animP.SetBool("WaitHit", false);
            }

            if (Player.GetComponent<Player>().IsHighLight)
                {
                cam.transform.DOMove(new Vector3(0, -3.64f, -10) ,0.2f).SetEase(Ease.InOutQuad);
                cam.DOOrthoSize(1.76F, 0.2f).SetEase(Ease.InOutQuad);
                    Highlighted = true;
                    if (animP.GetBool("WaitHit") && Input.GetKeyDown(KeyCode.Space) && !oneHit)
                    {
                    //animP.SetTrigger("IsHit");
                    //Debug.Log(2);
                    //if (AudioManager.Instance.SfxName("XuLi"))
                    //{
                    //    AudioManager.Instance.sfxSource.Pause();
                    //}
                    AudioManager.Instance._musicSource.Stop();
                    direction = maoPoint.transform.position - startPos.transform.position;
                    oneHit = true;
                    IsHit = true;
                        //maoPoint.SetActive(false);
                    }
                if (!IsWinHit /*&& !oneHit*/)
                {
                        ball.GetComponent<Ball>().MoveSpeed = OriginalSpeed * BallSlowScale;
                    }
                    //else if (!IsWinHit && oneHit)
                    //{
                    //    ball.GetComponent<Ball>().MoveSpeed = OriginalSpeed;
                    //}
                    if (IsHit)
                    {
                        IsHit = false;
                        //打击方向是否正确
                        RaycastHit2D hit;

                    hit = Physics2D.Raycast(startPos.transform.position, direction, 100f, LayerMask.GetMask("ball"));
                    //hit = Physics2D.Raycast(ball.transform.position, -direction, 100f, LayerMask.GetMask("Player"));
                        //是否处于可攻击范围
                        if (hit && Player.GetComponent<Player>().IsWinCircle)
                        {
                            IsWinHit = true;
                        }

                        if (IsWinHit)
                        {
                        //成功弹反
                        //animP.SetBool("IsReturn", true);
                        var sequence = DOTween.Sequence();
                        sequence.Append(ball.transform.DOMove(target.transform.position, 0.3f));
                        sequence.InsertCallback(0f, () =>
                        {
                            IsHitTime = true;
                        });
                        sequence.InsertCallback(0.3f, () =>
                        {
                            ball.SetActive(false);
                        });
                        sequence.InsertCallback(0.5f, () =>
                        {
                            IsHitTime = false;
                        });
                        animP.SetTrigger("WinHit");
                            if (Player.transform.Find("attack").GetComponent<CircleCollider2D>() == null)
                            Player.transform.Find("attack").AddComponent<CircleCollider2D>();
                            if (OriginalSpeed + 1f > MaxSpeed)
                                ball.GetComponent<Ball>().MoveSpeed = MaxSpeed;
                            else
                                ball.GetComponent<Ball>().MoveSpeed = OriginalSpeed + 1f;
                            //Player.GetComponent<Player>().IsHighLight = false;
                            winHit++;
                        }
                    else
                    {
                        animP.SetTrigger("IsHit");
                        //    //失败

                        //    pro = process.end;
                        //    //Player.GetComponent<Player>().IsHighLight = false;
                    }
                }


                }
                else
                {
                //if(winHit==4||winHit==8)
                //{
                //    ChangeableBarrier.transform.DOScale(ChangeableBarrier.transform.localScale * 0.8f, 0.05f);
                //}
                    cam.transform.DOMove(new Vector3(0, 0f, -10), 0.2f).SetEase(Ease.InOutQuad);
                    cam.DOOrthoSize(5f, 0.2f).SetEase(Ease.InOutQuad);
                    if (!IsWinHit && Highlighted)
                        ball.GetComponent<Ball>().MoveSpeed = OriginalSpeed;
                    OriginalSpeed = ball.GetComponent<Ball>().MoveSpeed;
                if(!IsHitTime)
                        IsWinHit = false;
                        if (Player.transform.Find("attack").GetComponent<CircleCollider2D>() != null)
                        {
                            Destroy(Player.transform.Find("attack").GetComponent<CircleCollider2D>());
                        }
                ////空格击球
                //    if (animP.GetBool("WaitHit") && Input.GetKeyDown(KeyCode.Space))
                //{
                //    animP.SetTrigger("IsHit");
                //    //animP.SetBool("IsReturn", true);
                //}
                if (Input.GetMouseButton(0)&&Input.GetKeyDown(KeyCode.Space))
                    {
                    //if (AudioManager.Instance.SfxName("XuLi"))
                    //{
                    //Debug.Log(3);
                    //    AudioManager.Instance.sfxSource.Pause();
                    //}
                    AudioManager.Instance._musicSource.Stop();
                    maoPoint.SetActive(false);
                        animP.SetTrigger("IsHit");
                    }
                    oneHit = false;
                }
            //}
            //else
            //{

            //    Inherit.Guanqia++;
            //    //TransitionManager.LoadScene(Inherit.Guanqia-1, transitionID, 0f);

            //}
        }
        else if (pro == process.end)
        {
            //Debug.Log(1);
            maoPoint.SetActive (false);
            AudioManager.Instance._musicSource.mute = true;
            animP.SetBool("IsDie", true);
            ball.transform.GetChild(0).gameObject.SetActive(false);
            ball.GetComponent<Ball>().IsEnd = true;
            if (Player.transform.Find("attack").GetComponent<CircleCollider2D>() != null)
            {
                Destroy(Player.transform.Find("attack").GetComponent<CircleCollider2D>());
            }
            if (Player.GetComponent<BoxCollider2D>() != null)
            {
                Destroy(Player.GetComponent<BoxCollider2D>());
            }
            if (ball.GetComponent<Rigidbody2D>()==null)
            {
                ball.AddComponent<Rigidbody2D>();

            }
            if (oneEnd)
            {
                oneEnd = false;
                var sequence = DOTween.Sequence();
                sequence.InsertCallback(1f, () =>
                {
                    failpanel.SetActive(true);
                    if(winHit>Inherit.Maxscore)
                    {
                        Inherit.Maxscore=winHit;
                    }
                    var scoreText = failpanel.transform.Find("score");
                    string scoreStr = winHit.ToString();
                    string text = "";
                    for (int i = 0; i < scoreStr.Length; i++)
                    {
                        text = text + "<sprite=" + scoreStr[i] + ">";
                    }
                    scoreText.GetComponent<TextMeshProUGUI>().text = text;

                    var MaxScore = failpanel.transform.Find("MaxScore");
                    string maxscoreStr = Inherit.Maxscore.ToString();
                    string maxtext = "";
                    for (int i = 0; i < maxscoreStr.Length; i++)
                    {
                        maxtext = maxtext + "<sprite=" + maxscoreStr[i] + ">";
                    }
                    MaxScore.GetComponent<TextMeshProUGUI>().text = maxtext;
                });
            }
        }
    }
    public void Again()
    {
        Inherit.score = 0;
        //Inherit.Guanqia = 1;
        TransitionManager.LoadScene(0, transitionID, 0f);
    }
}
