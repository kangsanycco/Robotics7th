using UnityEngine;

public class PlayerFire : MonoBehaviour
{
    public GameObject bulletFactory;
    public GameObject firePosition;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetMouseButtonDown(0)) // 만약 사용자가 발사 버튼(좌클릭)을 누르면
        {
            GameObject bullet = Instantiate(bulletFactory); // 총알 공장에서 총알을 만든다
            bullet.transform.position = firePosition.transform.position; // 총알을 발사한다 (총알을 총구 위치로 가져다둔다) 
        }
    }
}
