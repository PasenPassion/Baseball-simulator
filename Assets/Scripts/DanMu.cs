using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

public class DanMu : MonoBehaviour
{
    // Start is called before the first frame update
    //private Vector3 moveDir;
    //public float MoveSpeed;
    //int score = 0;
    //Vector3 position;
    //Vector3 normalize;
    float speed;
    Vector3 Dir;
    // Start is called before the first frame update
    void Awake()
    {
        speed = UnityEngine.Random.Range(4f, 8f);
        Dir = new Vector3(-1, 0, 0);
        //moveDir = new Vector3(UnityEngine.Random.Range(0f, 3f), UnityEngine.Random.Range(0f, 2f), 0);
        //moveDir = new Vector3(1, 1, 0);
        //GetComponent<Rigidbody2D>().velocity = moveDir;
        //string scoreStr = Inherit.score.ToString();
        //string text = "";
        //for (int i = 0; i < scoreStr.Length; i++)
        //{
        //    text = text + "<sprite=" + scoreStr[i] + ">";
        //}
        //GetComponent<TextMeshProUGUI>().text = text;
    }

    // Update is called once per frame
    void Update()
    {
            //Vector3 now;
            //now=transform.position;
            //now.x += Time.deltaTime * speed;
            //transform.position = now;
            transform.position += Dir * speed * Time.deltaTime;
        if(transform.position.x<-10)
        {
            Destroy(this.gameObject);
        }
        //if(transform.position.x <-12|| transform.position.x > 0)
        //{
        //    speed = -speed;
        //    //Dir = -Dir;
        //


        //transform.position += moveDir.normalized * Time.deltaTime * MoveSpeed;
        //float sizeX = transform.GetComponent<Renderer>().bounds.size.x / 2;
        //RaycastHit2D hit = Physics2D.Raycast(transform.position, moveDir, sizeX + 0.1f, LayerMask.GetMask("barrier"));
        //if (hit)
        //{
        //    Debug.Log(0);
        //}

    }
    //private void OnCollisionEnter2D(Collision2D collision)
    //{
    //    //collider是与挂载该脚本的物体碰撞的碰撞体，othercollider很少用
    //    //var nor = collision.GetContact(0).normal;
    //    Debug.Log(0);
    //}
}
