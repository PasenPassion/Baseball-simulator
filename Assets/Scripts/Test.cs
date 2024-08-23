using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Test : MonoBehaviour
{
    //所有录入的键
    public List<KeyCode> keys;
    //当前需要按的键
    public List<KeyCode> nowkeys;
    //所有键的图片
    public List<GameObject> keyImages;
    void Awake()
    {
        keys = new List<KeyCode>();
        nowkeys = new List<KeyCode>();
        keyImages = new List<GameObject>();
        //添加键图片，键都放在一个物体下作为子物体就可以调用这个方法
        for (int i = 0; i < transform.childCount; i++)
        {
            keyImages.Add(transform.GetChild(i).gameObject);
        }
        //将所有需要用到的键按图片的顺序添加进来
        keys.Add(KeyCode.Escape);
        keys.Add(KeyCode.Space);
        
    }

    // Update is called once per frame
    void Update()
    {
        bool IsSuccess=true;
        //判定按下
        for(int i = 0;i<nowkeys.Count;i++)
        {
            if (!Input.GetKey(nowkeys[i]))
            {
                IsSuccess = false;
            }
        }
    }
    void CreateRandomKeys()
    {
        //为了随机出十个键而产生的临时清单
        List<KeyCode> temp = keys;
        nowkeys.Clear();
        for (int i = 0; i < 10; i++)
        {
            int a = Random.Range(0, temp.Count);
            nowkeys.Add(temp[a]);
            //确保没有重复的键
            temp.RemoveAt(a);
            //找到随机出来的键在所有键位中对应的位置
            int index = keys.IndexOf(temp[a]);
            //改变对应键图片的透明度（变亮
            var _color = keyImages[index].gameObject.GetComponent<SpriteRenderer>().color;
            _color.a = 1;
            keyImages[index].gameObject.GetComponent<SpriteRenderer>().color = _color;
            
        }
    }
}
