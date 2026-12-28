using UnityEngine;
using ActUtlType64Lib;

public class LampConnector : MonoBehaviour
{
    private ActUtlType64 plc;
    public LampController green;
    public LampController yellow;
    public LampController red;

    void Start()
    {
        plc = new ActUtlType64();
        plc.ActLogicalStationNumber = 0;
        int ret = plc.Open();
        if(ret == 0)
        {
            Debug.Log("PLC와 정상적으로 연결되었습니다.");
        }
        else
        {
            Debug.LogError($"PLC와 연결되지 않았습니다. ({ret:x16})");
        }
    }

    private void OnDestroy()
    {
        if (plc == null)
            return;

        int ret =  plc.Close();
        if (ret == 0)
        {
            Debug.Log("PLC와 정상적으로 연결해제되었습니다.");
        }
        else
        {
            Debug.LogError($"PLC와 연결해제하지 못했습니다. ({ret:x16})");
        }
    }

    short[] _datas = new short[3];
    void Update()
    {
        int ret = plc.ReadDeviceRandom2("Y20\nY21\nY22", 3, out _datas[0]);
        if(ret != 0)
        {
            Debug.LogWarning($"PLC로부터 데이터를 불러오는데 실패했습니다 ({ret:x16})");
        }
        else
        {
            green.IsOn = _datas[0] != 0;
            yellow.IsOn = _datas[1] != 0;
            red.IsOn = _datas[2] != 0;
        }
    }
}
