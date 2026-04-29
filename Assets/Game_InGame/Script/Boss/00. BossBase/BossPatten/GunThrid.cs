using UnityEngine;

public class GunThrid : MonoBehaviour
{
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void Make()
    {
        for (int i = 0; i < 3; i++)
        {
            GameObject bullet = ObjectPool.instance.FindObj(PoolEnum.Bullet);
            bullet.transform.position = transform.position;

            Vector3 directionToPlayer = PlayerMain.Instance.transform.position - transform.position;

            Quaternion lookRot = Quaternion.LookRotation(directionToPlayer);

            float angleOffset = 30f * (1 - i);
            Quaternion spreadRot = Quaternion.Euler(0, angleOffset, 0);

            bullet.transform.rotation = lookRot * spreadRot;

            CyilnderBullet bulletsc = bullet.GetComponent<CyilnderBullet>();
            bulletsc.imdiateMove = true;
            bulletsc.rotateMode = false;
        }
    }
}
