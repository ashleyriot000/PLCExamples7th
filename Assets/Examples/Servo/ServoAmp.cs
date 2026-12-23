using UnityEngine;
using UnityEngine.Events;

public class ServoAmp : MonoBehaviour
{
    #region Variables
    //서보 앰프의 구동 방식 열거형
    public enum AmpType
    {
        Linear, 
        Rotary
    }

    //컨트롤 단위 열거형
    public enum ControlUnit
    {
        mm,         //직선 이동의 거리 단위
        degree,     //회전 각도 단위
        pulse       //서보 모터의 분해능의 1 이동
    }

    public enum AmpState
    {
        IDLE,           
        Jogging,        //수동 조작 상태
        Positioning,    //원하는 위치로 자동 이동하는 상태
        Homing_Search,  //원점 찾는 상태
        Homing_Retry,   //못찾아서 반대방향으로 전환해서 다시 시도
        Homing_Creep,   //원점 근처까지 와서 정밀 원점 찾는 상태
        Error,          //에러 고장
        Stop    
    }

    [Header("[1] 기구 및 단위 설정")]
    public AmpType ampType = AmpType.Linear;
    public ControlUnit controlUnit = ControlUnit.mm;

    [Header("[2] 기구 파라미터")]
    public float motorResolution = 131072f;     //서보 앰프의 분해능
    public float gearRatio = 1f;                //연결된 기어의 감속비
    public float ballscrewLead = 10f;           //서보 모터의 1회전당 전진 길이.

    [Header("[3] 속도 파라미터")]
    public float maxSpeed = 500f;               //위치 결정시 최대 속도(mm/s)
    public float jogSpeed = 100f;               //수동 운전시 속도(mm/s)
    public int defaultHomingDirection = 1;      //원점 복귀 기본 방향
    public float homingHighSpeed = 100f;        //원점 복귀시 최대 속도
    public float homingCreepSpeed = 20f;        //원점 복귀시 정밀 이동 속도

    [Header("[4] 가감속 시간")]
    public float accelTime = 100f;                //가감속 시간
    public float inPosWidth = 0.1f;             //타겟 포지션의 도착 오차 범위

    [Header("모니터링")]
    public float currentPos_Unit;               //설정한 단위로 표현
    public int currentPulse;                    //서보 앰프의 펄스값으로 표현

    [Header("센서 입력")]
    private bool isOnLimitSensorPositive = false;   //상한 리미트 센서의 감지 여부
    private bool isOnLimitSensorNegative = false;   //하한 리미트 센서의 감지 여부
    private bool isOnProximityDOG = false;      //근점 도그 센서의 감지 여부

    [Header("상태")]
    private bool isReady = false;       //명령을 받을 수 있는 상태인지 여부
    private bool isBusy = false;        //명령 수행중 여부
    private bool inPosition = false;    //위치 결정 오차 범위 안에 들어왔는지 여부
    private bool isError = false;       //에러 상태 여부
    private bool opr_Complete = false;  //원점 찾은 상태 여부
    private bool isStopped = false;     //정지상태 여부


    [Header("지령 저장 변수")]
    private bool cmd_ServoOn;           //서보 앰프에 전원을 켜라는 명령을 받으면 True
    private bool cmd_StartPos;          //지정 위치로 이동하라는 명령을 받으면 True
    private bool cmd_StartOPR;          //원점 복귀 명령을 받으면 true;
    private bool cmd_PreStartOPR;       //원점 복귀 명령을 이전에 내렸었는지 여부
    private bool cmd_JogForward;        //수동 조그 전진 명령을 받으면 true
    private bool cmd_JogReverse;        //수동 조그 후진 명령을 받으면 true
    private int cmd_TargetPulse;        //목표 위치의 펄스값

    private ConfigurableJoint slider;       //실제 이동을 제어하는 컴포넌트
    private Rigidbody rb;                   //중력과 마찰값을 실시간 제어하기위해 필요한 컴포넌트
    private float currentVelocity_Unit;     //현재 이동/회전 속도
    private float internalTarget_Unit;      //서보 내부의 실제 위치.

    [SerializeField] private AmpState currentState = AmpState.IDLE;
    private bool homingHitDog = false;      //원점 복귀시 근점 도그에 감지 여부
    private int homingDir = -1;
    private float homeOffset_Unit;          //원점을 찾은 이후의 위치 보정값
    #endregion

    #region Delegate
    public UnityEvent<int> onChangedPuls;       //펄스 신호값이 변경될 때 호출
    public UnityEvent<float> onChangedPosition; //위치값이 변경될 때 호출
    public UnityEvent<bool> onChangedReady;     //서보 준비 상태값이 변경될 때 호출
    public UnityEvent<bool> onChangedError;     //서보 에러 상태값이 변경될 때 호출
    public UnityEvent<bool> onChangedBusy;      //서보 BUSY 상태값이 변경될 때 호출
    public UnityEvent<bool> onChangedStop;      //서보 정지 상태값이 변경될 때 호출
    public UnityEvent<bool> onCompletedOPR;     //원점복귀 완료될 때 호출
    public UnityEvent onCompletedPositioning;   //위치 결정이 완료될 때 호출

  
    #endregion

    #region Property
    /// <summary>
    /// 현재 펄스값 프로퍼티
    /// </summary>
    public int GetCurrentPulse
    {
        get => currentPulse;
        private set
        {
            if (currentPulse == value)
                return;

            currentPulse = value;
            onChangedPuls?.Invoke(value);
        }
    }
    /// <summary>
    /// 현재 위치값 프로퍼티
    /// </summary>
    public float GetCurrentUnit
    {
        get => currentPos_Unit;
        private set
        {
            if (currentPos_Unit == value)
                return;

            currentPos_Unit = value;
            onChangedPosition?.Invoke(value);
        }
    }

    public bool IsOnLSP
    {
        get => isOnLimitSensorPositive;
        set => isOnLimitSensorPositive = value;
    }

    public bool IsOnLSN
    {
        get => isOnLimitSensorNegative;
        set => isOnLimitSensorNegative = value;
    }

    public bool IsOnPDog
    {
        get => isOnProximityDOG;
        set => isOnProximityDOG = value;
    }

    public bool IsReady
    {
        get => isReady;
        set
        {
            if (isReady == value)
                return;

            if(isReady = value)
            {
                //슬라이더에 토크값 적용.
                SetJointForce(100000);
            }
            else
            {
                //슬라이더에 토크값을 뺌.
                SetJointForce(0);
            }

            onChangedReady?.Invoke(value);
        }
    }

    public bool IsError
    {
        get => isError;
        private set
        {
            if (isError == value)
                return;

            isError = value;
            onChangedError?.Invoke(value);
        }
    }

    public bool IsBusy
    {
        get => isBusy;
        private set
        {
            if (isBusy == value)
                return;

            isBusy = value;
            onChangedBusy?.Invoke(value);
        }
    }

    public bool IsJogging
    {
        get => cmd_JogForward | cmd_JogReverse;
    }

    public bool IsStopped
    {
        get => isStopped;
        set
        {
            if (isStopped == value)
                return;

            if(isStopped = value)
            {
                //정지했을 때 해야하는 상태 값을 모두 바꾸기
                currentState = AmpState.Stop;
                cmd_StartOPR = false;
                cmd_StartPos = false;
                cmd_JogForward = false;
                cmd_JogReverse = false;
                inPosition = false;
                IsBusy = false;
            }
            else
            {
                currentState = AmpState.IDLE;
            }

            onChangedStop?.Invoke(value);
        }
    }

    public bool OPRComplete
    {
        get => opr_Complete;
        private set
        {
            if (opr_Complete == value)
                return;

            opr_Complete = value;
            onCompletedOPR?.Invoke(value);
        }
    }
    #endregion

    #region Method
    private void Awake()
    {
        if(slider == null)
        {
            slider = GetComponent<ConfigurableJoint>();
        }

        if(rb == null)
        {
            rb = GetComponent<Rigidbody>();
        }

        if(rb != null)
        {
            rb.automaticCenterOfMass = false;
            rb.automaticInertiaTensor = false;
            rb.inertiaTensorRotation = Quaternion.identity;
            rb.inertiaTensor = Vector3.one;
            rb.linearDamping = 35f;
        }
        //시작 위치를 계산
        float startPos = (ampType == AmpType.Linear) ?
            transform.localPosition.x * 1000f : transform.localRotation.eulerAngles.x;

        //물리적인 위치 알아내기
        currentPulse = PhysToPulse(-startPos);
        internalTarget_Unit = PulseToUnit(currentPulse);
        homeOffset_Unit = 0f;
    }
    private void SetJointForce(float force)
    {
        if(force > 0.1f)
        {
            rb.linearDamping = 0f;
            rb.useGravity = false;
        }
        else
        {
            rb.linearDamping = 35f;
            rb.useGravity = true;
        }

        JointDrive drive = new JointDrive
        {
            positionSpring = force,
            positionDamper = 150f,
            maximumForce = float.MaxValue,
            useAcceleration = true
        };

        if (ampType == AmpType.Linear)
            slider.xDrive = drive;
        else
            slider.angularXDrive = drive;
    }

    //계산된 위치값을 실제 물리 위치값으로 변환해서 적용하는 매서드
    private void ApplyPhysics(float value)
    {
        //작동방식이 선형일 경우
        if(ampType == AmpType.Linear)
        {
            float mmValue = value;
            if(controlUnit == ControlUnit.pulse)
            {
                mmValue = (value / motorResolution) * gearRatio * ballscrewLead;
            }

            slider.targetPosition = new Vector3(mmValue / 1000f, 0, 0);
        }
        else //작동방식이 회전 타입일 경우
        {
            float degValue = value;
            if(controlUnit == ControlUnit.pulse)
            {
                degValue = (value / motorResolution) * gearRatio * 360f;
            }

            //조인트에 목표 회전 값을 적용
            slider.targetRotation = Quaternion.Euler(degValue, 0, 0);
        }
    }

    //펄스 => 단위(mm/degree) 변환
    public float PulseToUnit(int currentPulse)
    {
        //입력받은 펄스값 / 모터 분해능 => 실제 회전수.
        float revs = (float)currentPulse / motorResolution;
        //서보 모터의 회전수 * 기어 감속비 => 샤프트의 회전수
        float shaftRevs = revs * gearRatio;
        float unitValue = 0f;

        if(controlUnit == ControlUnit.mm)
        {
            unitValue = shaftRevs * ballscrewLead;
        }
        else if(controlUnit == ControlUnit.degree)
        {
            unitValue = shaftRevs * 360f;
        }
        else
        {
            unitValue = currentPulse;
        }

        return unitValue + homeOffset_Unit;
    }

    //단위(mm/degree) => 펄스 신호로 변환
    public int PhysToPulse(float physicalVelocity)
    {
        //현재 이동값 - 원점 보정값 => 원점 기준 이동값
        float relativePos = physicalVelocity - homeOffset_Unit;

        //각 제어 방식에 맞게 샤프트의 회전수를 구하고
        float shaftRevs = (controlUnit == ControlUnit.mm) ? relativePos / ballscrewLead : relativePos / 360f;

        //샤프트 회전수 / 기어비 => 서보 모터의 실제 회전수
        float motorRevs = shaftRevs / gearRatio;

        return (int)(motorRevs * motorResolution);
    }

    private void SetupHoming()
    {
        //원점 복귀 명령을 수행하기 위해 세팅.
        currentState = AmpState.Homing_Search;
        homingDir = defaultHomingDirection;
        OPRComplete = false;
        inPosition = false;
        homingHitDog = false;
        isBusy = true;
    }

    private void CompletedHoming()
    {
        //현재 속도를 0으로 즉시 멈추고 위치를 고정.
        currentVelocity_Unit = 0f;
        //현재 위치를 기억해서 여기가 원점이라고 저장.
        homeOffset_Unit = internalTarget_Unit;

        //내외부에 원점을 확인됐음을 알림.
        OPRComplete = true;
        currentState = AmpState.IDLE;
        IsBusy = false;
    }

    public void ServoOn(bool isOn)
    {
        if(cmd_ServoOn = isOn)
        {
            //시작 위치를 찾아서 계산
            float startPos = (ampType == AmpType.Linear) ?
                transform.localPosition.x * 1000f : transform.localRotation.eulerAngles.x;
            //물리적인 위치 알아내기
            currentPulse = PhysToPulse(-startPos);
            internalTarget_Unit = PulseToUnit(currentPulse);
            homeOffset_Unit = internalTarget_Unit;
            ApplyPhysics(internalTarget_Unit);
            GetCurrentUnit = internalTarget_Unit - homeOffset_Unit;
            GetCurrentPulse = PhysToPulse(internalTarget_Unit);
        }
        else
        {
            IsReady = false;
            IsBusy = false;
            inPosition = false;
            IsError = false;
            OPRComplete = false;
            cmd_StartPos = false;
            cmd_StartOPR = false;
            cmd_PreStartOPR = false;
            cmd_JogForward = false;
            cmd_JogReverse = false;
            cmd_TargetPulse = 0;
            currentState = AmpState.IDLE;
        }
    }

    //해당 위치로 이동하는 매서드
    public void Positioning(int pulse)
    {
        if (!IsReady || IsStopped || IsError)
            return;

        if(IsBusy)
        {
            IsError = true;
            return;
        }

        cmd_TargetPulse = pulse;
        cmd_StartPos = true;
        IsBusy = true;
    }


    //에러 리셋 메서드
    public void ErrorReset()
    {
        if(isError)
        {
            IsError = false;
            IsBusy = false;

            if (currentState != AmpState.Stop)
                currentState = AmpState.IDLE;

            cmd_StartOPR = false;
            cmd_JogForward = false;
            cmd_JogReverse = false;
            cmd_StartPos = false;
            cmd_TargetPulse = 0;
        }
    }

    //수동 전진 이동 메서드
    public void JogForward(bool isOn)
    {
        if (!IsReady || IsStopped || IsError)
            return;

        if(IsBusy)
        {
            IsError = true;
            return;
        }

        cmd_JogForward = isOn;
    }

    public void JogReverse(bool isOn)
    {
        if (!IsReady || IsStopped || IsError)
            return;

        if (IsBusy)
        {
            IsError = true;
            return;
        }

        cmd_JogReverse = isOn;
    }

    public void Homing()
    {
        if (!IsReady || IsStopped || IsError)
            return;

        if (IsBusy)
        {
            IsError = true;
            return;
        }

        cmd_StartOPR = true;
    }

    private void FixedUpdate()
    {
        if (slider == null)
            return;

        if(!cmd_ServoOn)
        {
            IsReady = false;
            currentPos_Unit = 0f;
            return;
        }

        IsReady = true;

        bool isRisingEdge_OPR = cmd_StartOPR && !cmd_PreStartOPR;
        cmd_PreStartOPR = cmd_StartOPR;
        cmd_StartOPR = false;

        float targetVelocity = 0f;

        switch (currentState)
        {
            case AmpState.IDLE:
                if (cmd_JogForward | cmd_JogReverse)
                    currentState = AmpState.Jogging;
                else if(cmd_StartPos)
                    currentState = AmpState.Positioning;
                else if(isRisingEdge_OPR)
                {
                    if (opr_Complete)
                        Positioning(0);
                    else
                        SetupHoming();
                }
                break;
            case AmpState.Jogging:
                if (cmd_JogForward)
                    targetVelocity = jogSpeed;
                else if (cmd_JogReverse)
                    targetVelocity = -jogSpeed;
                else
                    currentState = AmpState.IDLE;
                break;
            case AmpState.Positioning:
                float targetPos = PulseToUnit(cmd_TargetPulse);
                float distance = targetPos - internalTarget_Unit;
                if(Mathf.Abs(distance) <= inPosWidth)
                {
                    targetVelocity = 0f;

                    //강제로 위치와 속도를 고정(떨림 방지)
                    currentVelocity_Unit = 0f;
                    internalTarget_Unit = targetPos;
                    ApplyPhysics(internalTarget_Unit);

                    IsBusy = false;
                    inPosition = true;
                    cmd_StartPos = false;
                    currentState = AmpState.IDLE;
                    onCompletedPositioning?.Invoke();
                }
                else
                {
                    inPosition = false;
                    if(Mathf.Abs(distance) < 2.0f)
                    {
                        targetVelocity = distance > 1f ?
                            Mathf.Sign(distance) * 10f : Mathf.Sign(distance);
                    }
                    else
                    {
                        //제동거리 예측
                        float stopDist = (Mathf.Abs(currentVelocity_Unit) * accelTime * 0.001f);
                        //제동거리보다 남은 거리가 짧으면 속도를 대폭 감소
                        if(Mathf.Abs(distance) < stopDist)
                        {
                            targetVelocity = distance * 2.0f;
                        }
                        else
                        {
                            targetVelocity = Mathf.Sign(distance) * maxSpeed;
                        }
                    }
                }
                break;
            case AmpState.Homing_Search:
                //원점을 모르는 상태 -> 찾아야 됨
                targetVelocity = homingHighSpeed * homingDir;
                if(isOnProximityDOG)
                {
                    currentState = AmpState.Homing_Creep;
                    homingHitDog = true;
                }
                else if((homingDir == -1) && isOnLimitSensorNegative || (homingDir == 1) && isOnLimitSensorPositive)
                {
                    currentVelocity_Unit = 0f;
                    homingDir = -homingDir;
                    currentState = AmpState.Homing_Retry;
                }
                break;
            case AmpState.Homing_Retry:
                targetVelocity = homingHighSpeed * homingDir;
                if(isOnProximityDOG)
                {
                    currentState = AmpState.Homing_Creep;
                    homingHitDog = true;
                }
                break;
            case AmpState.Homing_Creep:
                targetVelocity = homingCreepSpeed * defaultHomingDirection;
                if(!isOnProximityDOG && homingHitDog)
                {
                    CompletedHoming();
                    targetVelocity = 0f;
                }
                break;            
            case AmpState.Stop:
                targetVelocity = 0f;
                break;
            default:
                break;
        }


        bool isHoming = currentState == AmpState.Homing_Search ||
            currentState == AmpState.Homing_Retry ||
            currentState == AmpState.Homing_Creep;

        if(isOnLimitSensorPositive && targetVelocity > 0f)
        {
            // 일단 정지시키고
            targetVelocity = 0f;
            //원점복귀 상태인지 확인
            if(!isHoming)
            {
                IsError = true;
                IsBusy = false;
                currentState = AmpState.Error;
            }
        }

        if (isOnLimitSensorNegative && targetVelocity < 0f)
        {
            // 일단 정지시키고
            targetVelocity = 0f;
            //원점복귀 상태인지 확인
            if (!isHoming)
            {
                IsError = true;
                IsBusy = false;
                currentState = AmpState.Error;
            }
        }

        //가감속 적용하기
        float referenceSpeed = (currentState == AmpState.Jogging) ? jogSpeed : maxSpeed;
        float accelRate = referenceSpeed / (accelTime * 0.001f); //초당 속도 변화량
        //현재 초당 이동속도
        currentVelocity_Unit = Mathf.MoveTowards(currentVelocity_Unit, targetVelocity, accelRate * Time.fixedDeltaTime);

        //위치 적분
        internalTarget_Unit += currentVelocity_Unit * Time.fixedDeltaTime;

        //실제 물리적인 위치 적용.
        ApplyPhysics(internalTarget_Unit);
        GetCurrentUnit = internalTarget_Unit - homeOffset_Unit;
        GetCurrentPulse = PhysToPulse(internalTarget_Unit);
    }

    #endregion
}
