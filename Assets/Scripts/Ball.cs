using DG.Tweening;
using Unity.Burst.CompilerServices;
using UnityEngine;
public class Ball : MonoBehaviour
{
    public Vector3 moveDir;
    public float MoveSpeed;
    public bool IsEnd;
    public bool JustStart;
    public bool IsAttack;
    public GameStart game;
    //bool addOne;
    // Start is called before the first frame update
    void Awake()
    {
        //forward=new Vector3(2,1,0);//玩家决定的小球初始方向赋给小球
        IsEnd = false;
        JustStart = true;
        IsAttack = false;
        //addOne = false;
    }

    // Update is called once per frame
    void Update()
    {
        if (!IsEnd)
        {
            Vector3 oriPos = transform.position;//记录原来的位置
            transform.position += moveDir.normalized * Time.deltaTime * MoveSpeed;
            if(transform.position.x<-10||transform.position.x>10||
                transform.position.y<-6||transform.position.y>6)
            {
                game.pro = GameStart.process.shot;
                gameObject.SetActive(false);
                game.animP.SetTrigger("ShotIdle");
                JustStart = true;
                //Destroy(this.gameObject);
            }
            float length = (transform.position - oriPos).magnitude;//射线的长度
            Vector3 direction = transform.position - oriPos;//方向
            RaycastHit2D hitinfo;
            if (Physics2D.Raycast(oriPos, direction, length, LayerMask.GetMask("barrier")))
            {
                hitinfo = Physics2D.Raycast(oriPos, direction, length, LayerMask.GetMask("barrier"));
                if (hitinfo.collider.tag != "space")
                {
                    AudioManager.Instance.PlaySfx("collider");
                    if (hitinfo.collider.tag == "Danmu")
                    {
                        hitinfo.collider.transform.DOShakePosition(1f, 0.5f, 4, 30);
                    }
                    else
                    {
                        hitinfo.collider.transform.DOShakePosition(1f, 0.05f, 4, 0);

                    }
                    Vector3 collisionPoint = hitinfo.point;
                    Vector3 vect = hitinfo.normal;
                    Vector3 reflect = Vector3.Reflect(moveDir, vect);
                    moveDir = reflect;
                    //if (addOne)
                    //{
                    //    Inherit.score++;//反弹一次加一分
                    //    addOne = false;
                    //}

                }
            }
            if (!AudioManager.Instance._sfxSource.GetComponent<AudioSource>().isPlaying)
            {
                AudioManager.Instance._PlaySameTimeSfx();
            }
            MyOnCollision();
        }
    }

    private void MyOnCollision()
    {
        int index = LayerMask.GetMask("barrier");//把障碍物和墙壁在自定义的barrier图层
        float x=GetComponent<Renderer>().bounds.extents.x;
                //var sequence = DOTween.Sequence();
        RaycastHit2D hit = Physics2D.Raycast(transform.position, moveDir, x+0.1f, index);
        if (hit)
        {
            if(hit.collider.tag!="space")
            {
                JustStart = false;
                AudioManager.Instance.PlaySfx("collider");
                if (hit.collider.tag == "Danmu")
                {
                    hit.collider.transform.DOShakePosition(1f, 0.5f, 4, 30);
                }
                else
                {
                    var oriPos = hit.collider.transform.position;
                    var sequence = DOTween.Sequence();
                    sequence.Append(hit.collider.transform.DOShakePosition(0.5f, 0.05f, 3, 0));
                    sequence.Append(hit.collider.transform.DOMove(oriPos,0.1f));

                }
            }
            
                //{
                //    hit.collider.gameObject.GetComponent<Animator>().SetTrigger("shake");
                //    var danTrans = hit.collider.transform;
                //    //sequence.Append(danTrans.DOMoveY(danTrans.position.y + 0.1f, 1));
                //    //sequence.Append(danTrans.DOMoveY(danTrans.position.y - 0.1f, 1));
                //}
            //position = hit.collider.transform.position;//碰撞地址存储在position变量中
            //Vector3 collisionPoint = hit.point;
            //得到碰撞点法向量
            Vector3 vect = hit.normal;
            //将原方向向量关于法向量对称
            Vector3 reflect = Vector3.Reflect(moveDir, vect);
            moveDir = reflect;
            //if (addOne)
            //{
            //    Inherit.score++;//反弹一次加一分
            //    addOne = false;
            //}

        }
        else
        {
            //addOne = true;
        }
        int _index = LayerMask.GetMask("Player");
        RaycastHit2D _hit = Physics2D.Raycast(transform.position, moveDir, 100f, index);
        if (_hit&&!JustStart)
        {
            IsAttack = true;
        }
        else
            IsAttack = false;

    }
}