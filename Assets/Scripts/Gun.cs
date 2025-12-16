using System.Collections.Generic;
using UnityEngine;

public class Gun : MonoBehaviour
{
    public GameObject bulletPrefab;
    public Transform firePos;
    float elapseTime = 0;   
    public List<GameObject> bullets = new List<GameObject>();
    public int maxBulletNum = 10;
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    private void Start()
    {
        for (int i = 0; i < maxBulletNum; i++)
        {
            GameObject bullet = Instantiate(bulletPrefab);
            bullet.transform.SetParent(transform);

            bullet.SetActive(false);
            bullet.transform.position = firePos.position;

            bullets.Add(bullet);
        }
    }

    int btnClkCnt = 0;
    // Update is called once per frame
    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            if(btnClkCnt == maxBulletNum)
            {
                btnClkCnt = 0;
            }
            //총알을 생성한다.
            //GameObject bullet = Instantiate(bulletPrefab);
            //bullet.transform.position = firePos.positionl
            bullets[btnClkCnt].transform.SetParent(null);
            bullets[btnClkCnt].transform.position = firePos.position;

            bullets[btnClkCnt].SetActive(true);
			bullets[btnClkCnt].GetComponent<Bullet>().dir = firePos.forward;

            btnClkCnt++;
        }

        // Reload(장전): 날아갔던 총알을 초기화
        if (Input.GetKeyDown(KeyCode.LeftShift))
        {
            for (int i = 0; i < maxBulletNum; i++)
            {
                bullets[i].SetActive(false);
				bullets[i].transform.position = Vector3.zero;
			}
        }
    }
}
