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
    public float accelTime = 1f;                //가감속 시간
    public float inPosWidth = 0.1f;             //타겟 포지션의 도착 오차 범위

    [Header("모니터링")]
    public float currentPos_Unit;               //설정한 단위로 표현
    public int currentPulse;                    //서보 앰프의 펄스값으로 표현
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
    #endregion


}
