using UnityEngine;


/// <summary>
/// Sensing Area에 들어오는 물체의 정보를 트리거 한다
/// </summary>
public class Sensor : MonoBehaviour
{
    private void OnTrigerEnter(Collider other)
    {
        print("감지 시작:" + other.name);
    }

    private void OnTriggerStay(Collider other)
    {
        print("감지중:" + other.name);
    }

    private void OnTriggerExit(Collider other)
    {
        print("감지 종료:"+ other.name);
    }


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
