using UnityEngine;

public class ShaftController : MonoBehaviour
{
    [Header("Rotation Settings")]
    [Tooltip("목표 분당 회전수(RPM)")]
    [Delayed]
    public float targetRPM = 100f;

    [Tooltip("목표 속도에 도달하거나 멈출 때 걸리는 가감속 시간(초)")]
    public float accelerationTime = 1.0f;

    [Tooltip("회전할 축(기본:Y축")]
    public Vector3 rotationAxis = Vector3.up;

    public Rigidbody rb;
    private float _currentSpeedRadPerSec = 0f;      //현재 회전속도(라디안 이동거리/초)
    private float _velocitySmoothVelocity = 0f;     //내부 계산용(Mathf.SmoothDamp) 

    private void Awake()
    {
        if(rb == null)
            rb = GetComponent<Rigidbody>();

        if(rb != null)
        {
            rb.maxAngularVelocity = 600f;
            rb.automaticCenterOfMass = false;
            rb.automaticInertiaTensor = false;
            UpdateMaxAngularVelocity();
        }
    }

    private void FixedUpdate()
    {
        //1. RPM을 라디안/초단위로 변환
        //RPM * 6 * (PI / 180) = RPM * 0.10472...
        float targetSpeedRadPerSec = targetRPM * 6f * Mathf.Deg2Rad;


        //2. SmoothDamp 메서드를 이용해서 현재 속도를 목표 속도로 부드럽게 보간(가감속 시간 구현)
        _currentSpeedRadPerSec = Mathf.SmoothDamp(
            _currentSpeedRadPerSec,
            targetSpeedRadPerSec,
            ref _velocitySmoothVelocity,
            accelerationTime,
            Mathf.Infinity,
            Time.fixedDeltaTime);

        //3. Rigidbody에 각속도를 반영
        rb.angularVelocity = rotationAxis.normalized * _currentSpeedRadPerSec;
    }

    public void UpdateMaxAngularVelocity()
    {
        if (rb == null)
            return;

        float maxRequireRad = Mathf.Abs(targetRPM * 6f * Mathf.Deg2Rad);
        if(rb.maxAngularVelocity < maxRequireRad)
        {
            rb.maxAngularVelocity = maxRequireRad + 5f;
        }
    }

    public void SetRPM(float value)
    {
        targetRPM = value;
        UpdateMaxAngularVelocity();
    }
}
