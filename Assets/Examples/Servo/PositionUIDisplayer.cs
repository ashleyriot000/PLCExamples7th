using UnityEngine;
using UnityEngine.UI;

public class PositionUIDisplayer : MonoBehaviour
{
    public PositioningManager manager;
    public ServoAmp xAxis, yAxis, zAxis;
    public Text idText, positionXText, positionYText, positionZText;

    private int _positionX, _positionY, _positionZ;

    //처음 표가 생성될 때 해주어야 하는 코드(초기화)
    public void Initialize(int id, int x, int y, int z)
    {
        //내부 값 초기화.
        _positionX = x; 
        _positionY = y; 
        _positionZ = z;

        //텍스트에 문자열 적용
        idText.text = $"P{id:D3}";
        positionXText.text = _positionX.ToString();
        positionYText.text = _positionY.ToString();
        positionZText.text = _positionZ.ToString();

        //화면에 표시되도록 활성화
        gameObject.SetActive(true);
    }

    //서보 앰프에 가지고 있는 목적지위치로 이동 지령.
    public void Go()
    {
        xAxis.Positioning(_positionX);
        yAxis.Positioning(_positionY);
        zAxis.Positioning(_positionZ);
    }

    public void Delete(bool removeData)
    {    
        if (removeData)
            manager.RemoveData(this);

        Destroy(gameObject);
    }

    public void ChangeIndex(int index)
    {
        idText.text = $"P{index:D3}";
    }
}
