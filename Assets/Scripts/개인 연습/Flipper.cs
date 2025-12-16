using UnityEngine;
using UnityEngine.ProBuilder.MeshOperations;

public class Script : MonoBehaviour
{
    public HingeJoint leftHinge; // 힌지 조인트 설정
    public float motorSpeed; // 플리퍼 모터 속도
    public float motorForce; // 플리퍼 모터 힘

    // 튀어오르는 각도
    // 고정 위치

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        leftHinge = GetComponent<HingeJoint>(); // 현재 오브젝트의 HingeJoint를 가져옴
    }

    // Update is called once per frame
    void Update()
    {
        JointMotor motor = leftHinge.motor; // 모터 값을 가져오기

		if (Input.GetKey(KeyCode.LeftArrow))
		{
			motor.targetVelocity = motorSpeed;     // 위로
			motor.force = motorForce;
			leftHinge.motor = motor;
			leftHinge.useMotor = true;
		}
		else
		{
			motor.targetVelocity = -motorSpeed;    // 아래로
            motor.force = motorForce;       // 내려갈 땐 약하게
			leftHinge.motor = motor;
			leftHinge.useMotor = true;
		}
		motor.force = motorForce; // 모터 힘 설정
        leftHinge.motor = motor;  // 수정된 값을 다시 HingeJoint에 적용
    }
}
