using UnityEngine;

/// <summary>
/// Rigidbody의 Physics속성을 이용하여 물체에 힘을 주고 싶다.
/// 속성: rigidbody, 방향, forceMode
/// </summary>
public class Physic : MonoBehaviour
{
	public Rigidbody rb;
	public Transform target;
	public float power;
	Vector3 dir;
	private Vector3 originPos;

	// Start is called once before the first execution of Update after the MonoBehavior is created
	void Start()
	{
		rb = GetComponent<Rigidbody>();

		originPos = transform.position; // 처음 위치 저장
	}

	// 스페이스 버튼을 누르면, 나에게 Target 방향으로 힘을 준다.
	void Update()
	{
		if (Input.GetKeyDown(KeyCode.Space))
		{
			dir = target.position - transform.position; //  크기와 방향이 있는 벡터
			dir = dir.normalized * power;   //  크기가 1인 벡터 * power
											// enum 미리 정해져 있는 열거형임
			rb.AddForce(dir, ForceMode.Impulse);
		}

		if (Input.GetKey(KeyCode.Z) && Input.GetKeyDown(KeyCode.Space)) //getkeydown 누르는 순간만 getkey는 누르는 상태를 확인
		{
			rb.angularVelocity = Vector3.zero; //각속도(회전) 초기화 angularVelocity 회전 각속도
			rb.linearVelocity = Vector3.zero; //속도 초기화

			transform.position = originPos;
		}
	}
	/// <summary>
	/// Colider와 Rigidbody 필수
	/// </summary>
	/// <param name="collision">충돌된 물체의 정보</param>
	private void OnCollisionEnter(Collision collision)
	{
		print("충돌시작:" + collision.collider.name);
		print(collision.contacts[0].point);
	}

	private void OnCollisionStay(Collision collision)
	{
		print("충돌중:" + collision.collider.name);
	}

	private void OnCollisionExit(Collision collision)
	{
		print("충돌종료:" + collision.collider.name);
	}

}
