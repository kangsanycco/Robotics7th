using UnityEngine;

/// <summary>
/// Rigidbody의 Physics속성을 이용하여 물체에 힘을 주고 싶다.
/// 속성: rigidbody, 방향, forceMode
/// </summary>
public class PhysicsStudy : MonoBehaviour
{
	public Rigidbody rb;
	public Transform target;
	public float power;
	Vector3 dir;

	// Start is called once before the first execution of Update after the MonoBehavior is created
	void Start()
	{
		rb = GetComponent<Rigidbody>();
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
	}
}
