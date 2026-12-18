using UnityEngine;
using UnityEngine.Events;

public class OpticalSensor : MonoBehaviour
{
    [Header("감지 조건")]
    public LayerMask detectableMask;        //감지가능한 레이어 설정
    public string detectableTag;            //감지가능한 태그 설정
    public string detectableName;           //감지 가능한 이름 설정
    public float detectableDistance = 1f;   //감지 가능 거리

    [Header("선택사항")]
    public float lineWidth = 0.01f;         //레이저 굵기
    public Material defaultMaterial;
    public Material detectedMaterial;
    private LineRenderer _line;              //레이저를 렌더.

    public UnityEvent<bool> onChangeDetected;       //감지 변화에 대한 콜백 메서드들을 담는 델리게이트 변수    
    private Vector3 _detectedPoint;                 //감지한 위치.
    //프로퍼티
    private bool _hasDetected;
    public bool HasDetected
    {
        get => _hasDetected;
        private set
        {
            if(_hasDetected == value) 
                return;

            _hasDetected = value;
            onChangeDetected?.Invoke(value);
        }
    }

    private void Awake()
    {
        _line = GetComponent<LineRenderer>();
        if (_line == null)
            return;

        _line.useWorldSpace = true;
        _line.SetPositions(new Vector3[2]
        {
            transform.position, transform.position + transform.forward * detectableDistance
        });
        _line.material = defaultMaterial;
        _line.startWidth = lineWidth;
        _line.endWidth = lineWidth;
    }

    private void FixedUpdate()
    {
        //레이저 발사
        Ray ray = new Ray(transform.position, transform.forward);
        if(Physics.Raycast(ray, out RaycastHit hit, detectableDistance, detectableMask))
        {
            _detectedPoint = hit.point;

            if (!string.IsNullOrEmpty(detectableTag) && !hit.transform.gameObject.tag.Equals(detectableTag))
            {
                HasDetected = false;
                if(_line != null)
                {
                    _line.SetPosition(0, transform.position);
                    _line.SetPosition(1, transform.position + transform.forward * detectableDistance);
                    _line.material = defaultMaterial;
                }

                return;
            }


            if(!string.IsNullOrEmpty(detectableName) && !hit.transform.gameObject.name.Contains(detectableName))
            {
                HasDetected = false;
                if (_line != null)
                {
                    _line.SetPosition(0, transform.position);
                    _line.SetPosition(1, transform.position + transform.forward * detectableDistance);
                    _line.material = defaultMaterial;
                }

                return;
            }

            HasDetected = true;
            if(_line != null)
            {
                _line.SetPosition(0, transform.position);
                _line.SetPosition(1, _detectedPoint);
                _line.material = detectedMaterial;
            }
        }
        else
        {
            HasDetected = false;
            if (_line != null)
            {
                _line.SetPosition(0, transform.position);
                _line.SetPosition(1, transform.position + transform.forward * detectableDistance);
                _line.material = defaultMaterial;
            }
        }
    }
}
