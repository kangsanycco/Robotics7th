using UnityEngine;

public class EnemyManager : MonoBehaviour
{
    float minTime = 1;
    float maxTime = 5;
    float currentTime; // 현재 시간
    public float createTime = 1; // 일정 시간
    public GameObject enemyFactory; // 적 공장
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        currentTime += Time.deltaTime;// 시간이 흐르다가
        if(currentTime > createTime) // 현재 시간이 일정 시간을 초과한다면
        {
            GameObject enemy = Instantiate(enemyFactory); // 적 공장에서 적을 생성해
            enemy.transform.position = transform.position; // 내 위치에 갖다 놓고 싶다
            currentTime = 0; // 1초마다 적이 생성된다
            createTime = UnityEngine.Random.Range(minTime, maxTime);
        }
    }
}
