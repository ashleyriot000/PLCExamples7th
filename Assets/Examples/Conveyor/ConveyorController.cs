using realvirtual;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class ConveyorController : MonoBehaviour
{
    public ConveyorBelt belt;       //컨베이어 벨트 외관 제어
    public LayerMask movableMask;   //컨베이어 벨트 위에서 움직여야 하는 레이어 설정
    public string movableTag;       //컨베이어 벨트 위에서 움직여야 하는 태그 설정
    public string movableName;      //컨베이어 벨트 위에서 움직여야 하는 게임 오브젝트 이름 설정

    public float maxSpeed = 1f;     //초당 최대 이동 속도(m/s)
    public float targetSpeed = 0f;  //초당 지령 속도(m/s)
    public float currentSpeed = 0f; //현재 속도(m/s)

    private float _targetSpeed;     //명령 내려진 속도
    private List<Rigidbody> _triggerList = new List<Rigidbody>();

    public UnityEvent<bool> onChangedForward;   //정회전 On/Off 변화 콜백 메서드 델리게이트
    public UnityEvent<bool> onChangedReverse;   //역회전 On/Off 변화 콜백 메서드 델리게이트

    private bool _isOnForward;
    private bool _isOnReverse;

    public bool IsOnForward
    {
        get => _isOnForward; 
        set
        {
            //동일한 값이면 무시
            if (_isOnForward == value)
                return;

            if(_isOnForward = value)
            {
                _isOnReverse = false;
                onChangedReverse?.Invoke(false);
            }

            SetMoveDirection();
            onChangedForward?.Invoke(value);
        }
    }
    public bool IsOnReverse
    {
        get => _isOnReverse;
        set
        {
            //동일한 값이면 무시
            if (_isOnReverse == value)
                return;

            if (_isOnReverse = value)
            {
                _isOnForward = false;
                onChangedForward?.Invoke(false);
            }
            SetMoveDirection();
            onChangedReverse?.Invoke(value);
        }
    }


    private void Start()
    {
        if (belt == null)
            belt = GetComponent<ConveyorBelt>();

        if(belt != null)
        {
            belt.speed = 0f;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        //허용된 레이어가 아닌 경우 무시.
        if ((movableMask.value & 1 << other.gameObject.layer) == 0)
            return;

        //허용된 태그가 아닌 경우 무시
        if (!string.IsNullOrEmpty(movableTag) && !other.gameObject.tag.Equals(movableTag))
            return;

        //허용된 이름이 포함되지 않은 경우 무시
        if (!string.IsNullOrEmpty(movableName) && !other.gameObject.name.Contains(movableName))
            return;

        Rigidbody rb = other.attachedRigidbody;
        if(rb != null && !_triggerList.Contains(rb))
        {
            _triggerList.Add(rb);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        //허용된 레이어가 아닌 경우 무시.
        if ((movableMask.value & 1 << other.gameObject.layer) == 0)
            return;

        //허용된 태그가 아닌 경우 무시
        if (!string.IsNullOrEmpty(movableTag) && !other.gameObject.tag.Equals(movableTag))
            return;

        //허용된 이름이 포함되지 않은 경우 무시
        if (!string.IsNullOrEmpty(movableName) && !other.gameObject.name.Contains(movableName))
            return;

        Rigidbody rb = other.attachedRigidbody;
        if (rb != null && _triggerList.Contains(rb))
        {
            _triggerList.Remove(rb);
        }
    }

    private void FixedUpdate()
    {
        //현재 초당 속도를 계산함.
        currentSpeed = Mathf.MoveTowards(currentSpeed, _targetSpeed, maxSpeed * Time.fixedDeltaTime);
        belt.speed = currentSpeed;
        Vector3 moveDelta = currentSpeed * Time.fixedDeltaTime * transform.forward;
        //적용.
        foreach (Rigidbody rb in _triggerList)
        {
            rb.MovePosition(rb.position + moveDelta);
        }
    }

    private void SetMoveDirection()
    {
        _targetSpeed = 0f;
        if (_isOnForward)
            _targetSpeed = targetSpeed;
        if (_isOnReverse)
            _targetSpeed += -targetSpeed;
    }

    /// <summary>
    /// 목표 속도 설정
    /// </summary>
    /// <param name="speed">목표 이동 속도(m/s)</param>
    public void SetTargetSpeed(float speed)
    {
        _targetSpeed = 0f;
        targetSpeed = speed;
        if(speed > maxSpeed)
        {
            if (_isOnForward)
                _targetSpeed = maxSpeed;
            if (_isOnReverse)
                _targetSpeed += -maxSpeed;

            return;
        }

        if(speed < 0f)
        {
            _targetSpeed = 0f;
            return;
        }

        if (_isOnForward)
            _targetSpeed = speed;
        if (_isOnReverse)
            _targetSpeed += -speed;
    }
}
