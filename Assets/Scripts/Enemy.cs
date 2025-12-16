using UnityEngine;

public class Enemy : MonoBehaviour
{
    public float speed = 5; // 필요 속성: 이동 속도
    Vector3 dir;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        int randValue = UnityEngine.Random.Range(0, 10);
        if (randValue < 3)
        {
            GameObject target = GameObject.Find("Player"); // 플레이어를 찾아 target으로 하고 싶다
            dir = target.transform.position-transform.position;
            dir.Normalize();
        }
        else
        {
            dir = Vector3.back;
        }
    }

    // Update is called once per frame
    void Update()
    {
        // Vector3 dir = Vector3.back; // 방향을 구한다.
        transform.position += dir * speed * Time.deltaTime;
    }

    private void OnCollisionEnter(Collision other)
    {
        Destroy(other.gameObject);
        Destroy(gameObject);
    }
}
