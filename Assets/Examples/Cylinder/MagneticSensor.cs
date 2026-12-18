using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class MagneticSensor : MonoBehaviour
{
    public LayerMask detectableMask;    //감지 가능한 레이어.
    public string detectableTag;        //감지 가능한 태그.
    public string detectableName;       //감지 가능한 이름


    public List<Collider> triggerList = new List<Collider>();   //감지한 콜라이더들의 배열
    public UnityEvent<bool> onChangedDetected;      //감지 결과를 알림받고 싶어하는 매서드들을 넣는 이벤트변수. 델리게이트.


    private bool _hasDetected;
    public bool HasDetected
    {
        get => _hasDetected;
        private set
        {
            if (_hasDetected == value)
                return;

            _hasDetected = value;
            onChangedDetected?.Invoke(value);
        }
    }

    private void Awake()
    {
        Collider col = GetComponent<Collider>();
        if (col != null)
        {
            col.isTrigger = true;       //실수 방지하기위해 시작시 강제로 콜라이더의 IsTrigger를 true 변경한다.
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        //감지 가능한 레이어가 아니라면 무시.
        if ((detectableMask.value & 1 << other.gameObject.layer) == 0)
            return;

        //감지 가능한 태그가 입력되어 있으면서 태그가 다르면 무시
        if (!string.IsNullOrEmpty(detectableTag) && !other.gameObject.tag.Equals(detectableTag))
            return;

        //감지 가능한 이름이 입력되어 있으면서 이름이 포함되어 있지 않으면 무시
        if (!string.IsNullOrEmpty(detectableName) && !other.gameObject.name.Contains(detectableName))
            return;

        if (triggerList.Contains(other))
            return;

        triggerList.Add(other);
        HasDetected = triggerList.Count > 0;
    }

    private void OnTriggerExit(Collider other)
    {
        //감지 가능한 레이어가 아니라면 무시.
        if ((detectableMask.value & 1 << other.gameObject.layer) == 0)
            return;

        //감지 가능한 태그가 입력되어 있으면서 태그가 다르면 무시
        if (!string.IsNullOrEmpty(detectableTag) && !other.gameObject.tag.Equals(detectableTag))
            return;

        //감지 가능한 이름이 입력되어 있으면서 이름이 포함되어 있지 않으면 무시
        if (!string.IsNullOrEmpty(detectableName) && !other.gameObject.name.Contains(detectableName))
            return;

        if (!triggerList.Contains(other))
            return;

        triggerList.Remove(other);
        HasDetected = triggerList.Count > 0;
    }

}
