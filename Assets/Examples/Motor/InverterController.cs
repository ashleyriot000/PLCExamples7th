using System;
using UnityEngine;
using UnityEngine.Events;

public class InverterController : MonoBehaviour
{
    #region Variables
    //회전축 열거형
    public enum RotateAxis
    {
        None, 
        XAxis,
        YAxis,
        ZAxis,
        Max = int.MaxValue
    }

    [Header("인버터 파라미터(Settings)")]
    public RotateAxis axis = RotateAxis.XAxis;
    [Delayed] public float maxFrequency = 60f;      //최대 주파수(hz)
    [Delayed] public float maxRPM = 1800f;          //정격 회전수
    [Delayed] public float accelTime = 1.0f;        //가속시간(0 -> 최대 회전 속도까지 도달하는 데 걸리는 시간)
    [Delayed] public float decelTime = 1.0f;        //감속시간(최대 -> 0 까지 도달하는 데 걸리는 시간)

    [Header("제어 입력")]
    public bool STF = false;                        //정회전 신호
    public bool STR = false;                        //역회전 신호
    [Delayed] public float targetHz = 0f;           //지령 주파수
    [SerializeField] private float _currentHz;       //현재 주파수
    [SerializeField] private float _currentRPM;      //현재 RPM

    public float GetCurrentHz => Mathf.Abs(_currentHz);        //현재 주파수 프로퍼티
    public float GetCurrentRPM => Mathf.Abs(_currentRPM);      //현재 RPM 프로퍼티

    public Rigidbody shaft;

    public UnityEvent<bool> onChangedSTF;           //정방향 회전신호 변화에 따른 콜백 함수를 담는 델리게이트
    public UnityEvent<bool> onChangedSTR;           //역방향 회전신호 변화에 따른 콜백 함수를 담는 델리게이트
    public UnityEvent<float> onChangedHz;           //현재 Hz 주파수의 변화에 따른 콜백 함수를 담는 델리게이트
    public UnityEvent<float> onChangedRPM;           //현재 RPM변화에 따른 콜백 함수를 담는 델리게이트

    //정방향 신호 변화 프로퍼티
    public bool IsOnSTF
    {
        get => STF;
        set
        {
            if (STF == value)
                return;

            if(STF = value)
            {
                STR = false;
                onChangedSTR?.Invoke(false);
            }

            onChangedSTF?.Invoke(value);
        }
    }

    //역방향 신호 변화 프로퍼티
    public bool IsOnSTR
    {
        get => STR;
        set
        {
            if (STR == value)
                return;

            if (STR = value)
            {
                STF = false;
                onChangedSTF?.Invoke(false);
            }

            onChangedSTR?.Invoke(value);
        }
    }

    public float CurrentHz
    {
        get => _currentHz;
        private set
        {
            if (_currentHz == value)
                return;

            _currentHz = value;

            onChangedHz?.Invoke(Mathf.Abs(value));
        }
    }
    public float CurrentRPM
    {
        get => _currentRPM;
        private set
        {
            if (_currentRPM == value)
                return;

            _currentRPM = value;
            onChangedRPM?.Invoke(Mathf.Abs(value));
        }
    }
    #endregion

    #region Method
    private void Awake()
    {
        if (shaft == null)
            shaft = GetComponent<Rigidbody>();

        if(shaft != null)
        {
            shaft.maxAngularVelocity = 6000f;
            shaft.constraints = RigidbodyConstraints.FreezePosition;

            switch (axis)
            {
                case RotateAxis.XAxis:
                    shaft.constraints |= RigidbodyConstraints.FreezeRotationY | RigidbodyConstraints.FreezeRotationZ;
                    break;
                case RotateAxis.YAxis:
                    shaft.constraints |= RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;
                    break;
                case RotateAxis.ZAxis:
                    shaft.constraints |= RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationY;
                    break;
                default:
                    break;
            }

            shaft.useGravity = false;
            shaft.automaticCenterOfMass = false;
            shaft.automaticInertiaTensor = false;
            shaft.inertiaTensorRotation = Quaternion.identity;
            shaft.inertiaTensor = Vector3.one;
        }
    }


    private void FixedUpdate()
    {
        //1. 최종적인 타겟 주파수를 알아내고
        float finalTargetHz = 0f;

        if (STF && !STR) finalTargetHz = targetHz;
        else if(STR && !STF) finalTargetHz = -targetHz;

        //2. 가감속 로직을 통해서 현재 주파수를 계산하고
        float rampRate = maxFrequency / (finalTargetHz != 0 ? accelTime : decelTime);
        CurrentHz = Mathf.MoveTowards(CurrentHz, finalTargetHz, rampRate * Time.fixedDeltaTime);

        //3. 주파수 -> RPM -> Rad/s 변환
        CurrentRPM = (CurrentHz / maxFrequency) * maxRPM;
        float radPerSec = CurrentRPM * Mathf.PI / 30f;

        //4. 회전 적용
        Vector3 rotateAxis = axis switch
        {
            RotateAxis.XAxis => transform.right,
            RotateAxis.YAxis => transform.up,
            RotateAxis.ZAxis => transform.forward,
            _ => Vector3.zero

        };

        shaft.angularVelocity = rotateAxis * radPerSec;
    }

    public void ChangeFrequency(float frequency)
    {
        targetHz = Mathf.Clamp(frequency, 0f, maxFrequency);
    }
    #endregion

}
