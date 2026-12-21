using UnityEngine;
using UnityEngine.Events;

public class RollerConveyorController : MonoBehaviour
{
    public HingeJoint[] rollers;

    public int maxRPM = 60;     //정격 회전수(분단 회전수)

    [Min(0.1f)]
    public float accelTime = 1f; //가감속 시간

    private float _maxVelocity;     //최대 속도
    private float _targetVelocity;  //목표 속도
    private float _currentVelocity; //현재 속도

    public UnityEvent<bool> onChangedForward;       //정회전 이벤트 콜백 델리게이트
    public UnityEvent<bool> onChangedReverse;       //역회전 이벤트 콜백 델리게이트


    private bool _isOnForward;
    private bool _isOnReverse;

    public bool IsOnForward
    {
        get => _isOnForward;
        set
        {
            if (_isOnForward == value)
                return;

            if(_isOnForward = value)
            {
                _isOnReverse = false;
                onChangedReverse?.Invoke(false);
            }

            CalculateTargetSpeed(_isOnForward, _isOnReverse);
            onChangedForward?.Invoke(value);
        }
    }

    public bool IsOnReverse
    {
        get => _isOnReverse;
        set
        {
            if (_isOnReverse == value)
                return;

            if (_isOnReverse = value)
            {
                _isOnForward = false;
                onChangedForward?.Invoke(false);
            }
            CalculateTargetSpeed(_isOnForward, _isOnReverse);
            onChangedReverse?.Invoke(value);
        }
    }

    private void CalculateTargetSpeed(bool isOnForward, bool isOnReverse)
    {
        if(isOnForward == isOnReverse)
        {
            _targetVelocity = 0f;
            return;
        }

        if(isOnForward)
        {
            _targetVelocity = _maxVelocity;
            return;
        }

        _targetVelocity = -_maxVelocity;
    }

    private void Start()
    {
        //RPM * 6 => 초당 회전 각속도
        _maxVelocity = maxRPM * 6f;
    }

    private void FixedUpdate()
    {
        //현재 초당 회전 각속도를 구하기
        _currentVelocity =
            Mathf.MoveTowards(_currentVelocity, _targetVelocity,
            (_maxVelocity / accelTime) * Time.fixedDeltaTime);

        //모든 롤러에 동일한 각속도로 적용.
        foreach(var roller in rollers)
        {
            var motor = roller.motor;
            motor.targetVelocity = _currentVelocity;
            roller.motor = motor;
        }
    }
#if UNITY_EDITOR
    private void OnValidate()
    {
        //초당 최대 각속도 다시 구하기
        _maxVelocity = maxRPM * 6f;
    }

#endif
}
