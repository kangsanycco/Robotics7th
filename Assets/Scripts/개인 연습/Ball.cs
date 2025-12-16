using UnityEngine;

public class Ball : MonoBehaviour
{
    public float speed;
	public float moveForce; // 힘의 크기 변수
	public Rigidbody rigid; // 공의 Rigidbody 컴포넌트를 저장(중력이나 힘 등의 물리력)

	// 
	// Start is called once before the first execution of Update after the MonoBehaviour is created
	void Start()
    {
        rigid = GetComponent<Rigidbody>(); // Rigid의 컴포넌트를 찾아서 rigid 변수에 저장
    }

    void update()
    {
        
    }

    // Update is called once per frame
    void FixedUpdate()
    {
		if (Input.GetKeyDown(KeyCode.Space))  // 스페이스를 누르는 순간 1번만 실행
        {
            rigid.AddForce(Vector3.up * moveForce, ForceMode.Impulse); // 위쪽 방향으로 50f 만큼의 순간적인 힘을 준다
        }// 스페이스바를 누르면 위로 볼에 힘을 준다
 
    }
}
