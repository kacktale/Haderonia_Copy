using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

public class MakeCylinder : MonoBehaviour
{
    List<GameObject> moveList;
    List<GameObject> roots;
    List<List<CyilnderBullet>> bullets;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        roots = new List<GameObject>();
        moveList = new List<GameObject>();
        bullets = new List<List<CyilnderBullet>>();
    }

    // Update is called once per frame
    void Update()
    {

    }

    public void Make(int bulletCount = 4)
    {
        GameObject root = ObjectPool.instance.FindObj(PoolEnum.BulletRoot);
        root.transform.position = transform.position;
        roots.Add(root);
        Transform rotateObj = root.transform.GetChild(0);
        List<CyilnderBullet> tempList = new List<CyilnderBullet>();
        for (int i = 0; i < bulletCount; i++)
        {
            GameObject bullet = ObjectPool.instance.FindObj(PoolEnum.Bullet);
            CyilnderBullet bulletsc = bullet.GetComponent<CyilnderBullet>();
            tempList.Add(bulletsc);
            bullet.transform.SetParent(rotateObj);
            float deg = (360 / bulletCount) * i;
            float radian = deg * Mathf.Deg2Rad;
            Vector3 pos = new Vector3(Mathf.Cos(radian), transform.position.y, Mathf.Sin(radian));
            bulletsc.startPos = pos;
            bullet.transform.localPosition = pos;
        }
        bullets.Add(tempList);
    }

    public void Wide(int tag)
    {
        foreach (CyilnderBullet bullet in bullets[tag])
        {
            bullet.StartGapWide();
        }
    }
    public void Short(int tag)
    {
        foreach (CyilnderBullet bullet in bullets[tag])
        {
            bullet.StartGapShort();
        }
    }
    public void Nomal(int tag)
    {
        foreach (CyilnderBullet bullet in bullets[tag])
        {
            bullet.StartGapNomal();
        }
    }
    public void GoToPlayer()
    {
        transform.LookAt(PlayerMain.Instance.transform.position);
    }
    public void DestroyRoot(GameObject obj)
    {
        int tag = roots.IndexOf(obj);
        roots.Remove(obj);
        obj.SetActive(false);
        List<CyilnderBullet> temp = bullets[tag];
        for(int i = 0;i< obj.transform.childCount;i++)
        {
            GameObject bullet = obj.transform.GetChild(i).gameObject;
            bullet.SetActive(false);
        }
        bullets.Remove(temp);
    }
}
