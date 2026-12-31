using System;
using UnityEditor;
using UnityEngine;

public class CartecianRobotConnector : MXObject
{
    public ServoAmp axisX, axisY, axisZ;

    public PositioningManager manager;
    public float feedbackTime = 0.3f;

    //명령 신호
    public DeviceAddress plcReadyAddress = new DeviceAddress("PLC Ready");
    public DeviceAddress moduleReadyAddress = new DeviceAddress("Module Ready");
    public DeviceAddress servoAllOnAddress = new DeviceAddress("Servo All On");
    public DeviceAddress servoAllReadyAddress = new DeviceAddress("Servo All Ready");

    public DeviceAddress axisXJogFWDAddress = new DeviceAddress("X축 JOG 전진 신호");
    public DeviceAddress axisXJogRVSAddress = new DeviceAddress("X축 JOG 후진 신호");
    public DeviceAddress axisYJogFWDAddress = new DeviceAddress("Y축 JOG 전진 신호");
    public DeviceAddress axisYJogRVSAddress = new DeviceAddress("Y축 JOG 후진 신호");
    public DeviceAddress axisZJogFWDAddress = new DeviceAddress("Z축 JOG 전진 신호");
    public DeviceAddress axisZJogRVSAddress = new DeviceAddress("Z축 JOG 후진 신호");

    public DeviceAddress axisXPosAddress = new DeviceAddress("X축 위치결정 기동 신호");
    public DeviceAddress axisYPosAddress = new DeviceAddress("Y축 위치결정 기동 신호");
    public DeviceAddress axisZPosAddress = new DeviceAddress("Z축 위치결정 기동 신호");

    public DeviceAddress axisXPosNumAddress = new DeviceAddress("X축 위치결정 기동 번호");
    public DeviceAddress axisYPosNumAddress = new DeviceAddress("Y축 위치결정 기동 번호");
    public DeviceAddress axisZPosNumAddress = new DeviceAddress("Z축 위치결정 기동 번호");

    public DeviceAddress axisXStopAddress = new DeviceAddress("X축 정지 신호");
    public DeviceAddress axisYStopAddress = new DeviceAddress("Y축 정지 신호");
    public DeviceAddress axisZStopAddress = new DeviceAddress("Z축 정지 신호");

    public DeviceAddress axisXRstAddres = new DeviceAddress("X축 리셋 신호");
    public DeviceAddress axisYRstAddres = new DeviceAddress("Y축 리셋 신호");
    public DeviceAddress axisZRstAddres = new DeviceAddress("Z축 리셋 신호");

    //피드백 신호
    public DeviceAddress axisXReceivedAddress = new DeviceAddress("X축 기동 완료 피드백");
    public DeviceAddress axisYReceivedAddress = new DeviceAddress("Y축 기동 완료 피드백");
    public DeviceAddress axisZReceivedAddress = new DeviceAddress("Z축 기동 완료 피드백");

    public DeviceAddress axisXBusyAddress = new DeviceAddress("X축 BUSY 피드백");
    public DeviceAddress axisYBusyAddress = new DeviceAddress("Y축 BUSY 피드백");
    public DeviceAddress axisZBusyAddress = new DeviceAddress("Z축 BUSY 피드백");

    public DeviceAddress axisXErrorAddress = new DeviceAddress("X축 ERROR 피드백");
    public DeviceAddress axisYErrorAddress = new DeviceAddress("Y축 ERROR 피드백");
    public DeviceAddress axisZErrorAddress = new DeviceAddress("Z축 ERROR 피드백");

    public DeviceAddress axisXCompletedAddress = new DeviceAddress("X축 위치 결정 완료 피드백");
    public DeviceAddress axisYCompletedAddress = new DeviceAddress("Y축 위치 결정 완료 피드백");
    public DeviceAddress axisZCompletedAddress = new DeviceAddress("Z축 위치 결정 완료 피드백");

    //로컬 변수
    private bool _haveToExecuteAxisX;   //x축 위치결정 명령을 받은 상태
    private bool _haveToExecuteAxisY;   //y
    private bool _haveToExecuteAxisZ;   //z

    private int _axisXPositioningNum;    //x축 위치결정 번호
    private int _axisYPositioningNum;    //y축 위치결정 번호
    private int _axisZPositioningNum;    //z축 위치결정 번호

    private bool _completedAxisXPositioning;    //x축 위치 결정 완료 여부
    private bool _completedAxisYPositioning;    //y축 위치 결정 완료 여부
    private bool _completedAxisZPositioning;    //z축 위치 결정 완료 여부

    private float _remainAxisXCompleted;        //x축 위치 결정 완료 OFF 시간
    private float _remainAxisYCompleted;        //y축 위치 결정 완료 OFF 시간
    private float _remainAxisZCompleted;        //z축 위치 결정 완료 OFF 시간

    //프로퍼티
    private bool _axisXBusy;
    public bool AxisXBusy
    {
        get => _axisXBusy;
        set
        {
            if (_axisXBusy == value)
                return;

            _axisXBusy = value;
            if (axisXBusyAddress.useDevice)
                MXRequester.Get.AddSetDeviceRequest(axisXBusyAddress.address, (short)(value ? 1 : 0));
        }
    }

    private bool _axisYBusy;
    public bool AxisYBusy
    {
        get => _axisYBusy;
        set
        {
            if (_axisYBusy == value)
                return;

            _axisYBusy = value;
            if (axisYBusyAddress.useDevice)
                MXRequester.Get.AddSetDeviceRequest(axisYBusyAddress.address, (short)(value ? 1 : 0));
        }
    }
    private bool _axisZBusy;
    public bool AxisZBusy
    {
        get => _axisZBusy;
        set
        {
            if (_axisZBusy == value)
                return;

            _axisZBusy = value;
            if (axisZBusyAddress.useDevice)
                MXRequester.Get.AddSetDeviceRequest(axisZBusyAddress.address, (short)(value ? 1 : 0));
        }
    }

    private bool _axisXError;
    public bool AxisXError
    {
        get => _axisXError;
        set
        {
            if (_axisXError == value)
                return;

            _axisXError = value;
            if (axisXErrorAddress.useDevice)
                MXRequester.Get.AddSetDeviceRequest(axisXErrorAddress.address, (short)(value ? 1 : 0));
        }
    }
    private bool _axisYError;
    public bool AxisYError
    {
        get => _axisYError;
        set
        {
            if (_axisYError == value)
                return;

            _axisYError = value;
            if (axisYErrorAddress.useDevice)
                MXRequester.Get.AddSetDeviceRequest(axisYErrorAddress.address, (short)(value ? 1 : 0));
        }
    }
    private bool _axisZError;
    public bool AxisZError
    {
        get => _axisZError;
        set
        {
            if (_axisZError == value)
                return;

            _axisZError = value;
            if (axisZErrorAddress.useDevice)
                MXRequester.Get.AddSetDeviceRequest(axisZErrorAddress.address, (short)(value ? 1 : 0));
        }
    }

    private void Start()
    {
        if (plcReadyAddress.useDevice)
            MXRequester.Get.AddDeviceAddress(plcReadyAddress.address, PLCReady);
        if (servoAllOnAddress.useDevice)
            MXRequester.Get.AddDeviceAddress(servoAllOnAddress.address, ServoAllOn);

        if (axisXJogFWDAddress.useDevice)
            MXRequester.Get.AddDeviceAddress(axisXJogFWDAddress.address, AxisXJogFWD);
        if (axisYJogFWDAddress.useDevice)
            MXRequester.Get.AddDeviceAddress(axisYJogFWDAddress.address, AxisYJogFWD);
        if (axisZJogFWDAddress.useDevice)
            MXRequester.Get.AddDeviceAddress(axisZJogFWDAddress.address, AxisZJogFWD);

        if (axisXJogRVSAddress.useDevice)
            MXRequester.Get.AddDeviceAddress(axisXJogRVSAddress.address, AxisXJogRVS);
        if (axisYJogRVSAddress.useDevice)
            MXRequester.Get.AddDeviceAddress(axisYJogRVSAddress.address, AxisYJogRVS);
        if (axisZJogRVSAddress.useDevice)
            MXRequester.Get.AddDeviceAddress(axisZJogRVSAddress.address, AxisZJogRVS);

        if (axisXPosAddress.useDevice)
            MXRequester.Get.AddDeviceAddress(axisXPosAddress.address, StartAxisXPositioning);
        if (axisYPosAddress.useDevice)
            MXRequester.Get.AddDeviceAddress(axisYPosAddress.address, StartAxisYPositioning);
        if (axisZPosAddress.useDevice)
            MXRequester.Get.AddDeviceAddress(axisZPosAddress.address, StartAxisZPositioning);

        if (axisXPosNumAddress.useDevice)
            MXRequester.Get.AddDeviceAddress(axisXPosNumAddress.address, SetAxisXPositioning);
        if (axisYPosNumAddress.useDevice)
            MXRequester.Get.AddDeviceAddress(axisYPosNumAddress.address, SetAxisYPositioning);
        if (axisZPosNumAddress.useDevice)
            MXRequester.Get.AddDeviceAddress(axisZPosNumAddress.address, SetAxisZPositioning);

        if (axisXStopAddress.useDevice)
            MXRequester.Get.AddDeviceAddress(axisXStopAddress.address, StopAxisX);
        if (axisYStopAddress.useDevice)
            MXRequester.Get.AddDeviceAddress(axisYStopAddress.address, StopAxisY);
        if (axisZStopAddress.useDevice)
            MXRequester.Get.AddDeviceAddress(axisZStopAddress.address, StopAxisZ);

        if (axisXRstAddres.useDevice)
            MXRequester.Get.AddDeviceAddress(axisXRstAddres.address, ResetAxisX);
        if (axisYRstAddres.useDevice)
            MXRequester.Get.AddDeviceAddress(axisYRstAddres.address, ResetAxisY);
        if (axisZRstAddres.useDevice)
            MXRequester.Get.AddDeviceAddress(axisZRstAddres.address, ResetAxisZ);

    }

    private void PLCReady(short obj)
    {
        if (moduleReadyAddress.useDevice)
            MXRequester.Get.AddSetDeviceRequest(moduleReadyAddress.address, obj);
    }

    private void ServoAllOn(short obj)
    {
        if (servoAllReadyAddress.useDevice)
            MXRequester.Get.AddSetDeviceRequest(servoAllReadyAddress.address, obj);

        axisX.ServoOn(obj != 0);
        axisY.ServoOn(obj != 0);
        axisZ.ServoOn(obj != 0);
    }

    private void AxisXJogFWD(short obj)
    {
        axisX.JogForward(obj != 0);
    }

    private void AxisYJogFWD(short obj)
    {
        axisY.JogForward(obj != 0);
    }

    private void AxisZJogFWD(short obj)
    {
        axisZ.JogForward(obj != 0);
    }

    private void AxisXJogRVS(short obj)
    {
        axisX.JogReverse(obj != 0);
    }

    private void AxisYJogRVS(short obj)
    {
        axisY.JogReverse(obj != 0);
    }

    private void AxisZJogRVS(short obj)
    {
        axisZ.JogReverse(obj != 0);
    }

    private void StartAxisXPositioning(short obj)
    {
        if(obj != 0)
        {
            _haveToExecuteAxisX = true;
        }
        else
        {
            if (axisXReceivedAddress.useDevice)
                MXRequester.Get.AddSetDeviceRequest(axisXReceivedAddress.address, 0);
        }
    }

    private void StartAxisYPositioning(short obj)
    {
        if (obj != 0)
        {
            _haveToExecuteAxisY = true;
        }
        else
        {
            if (axisYReceivedAddress.useDevice)
                MXRequester.Get.AddSetDeviceRequest(axisYReceivedAddress.address, 0);
        }
    }

    private void StartAxisZPositioning(short obj)
    {
        if (obj != 0)
        {
            _haveToExecuteAxisZ = true;
        }
        else
        {
            if (axisZReceivedAddress.useDevice)
                MXRequester.Get.AddSetDeviceRequest(axisZReceivedAddress.address, 0);
        }
    }

    private void SetAxisXPositioning(short obj)
    {
        _axisXPositioningNum = obj;
    }

    private void SetAxisYPositioning(short obj)
    {
        _axisYPositioningNum = obj;
    }

    private void SetAxisZPositioning(short obj)
    {
        _axisZPositioningNum = obj;
    }

    private void StopAxisX(short obj)
    {
        axisX.IsStopped = obj != 0;
    }

    private void StopAxisY(short obj)
    {
        axisY.IsStopped = obj != 0;
    }

    private void StopAxisZ(short obj)
    {
        axisZ.IsStopped = obj != 0;
    }

    private void ResetAxisX(short obj)
    {
        if(obj != 0)
            axisX.ErrorReset();
    }

    private void ResetAxisY(short obj)
    {
        if (obj != 0)
            axisY.ErrorReset();
    }

    private void ResetAxisZ(short obj)
    {
        if (obj != 0)
            axisZ.ErrorReset();
    }

    private void Update()
    {
        if(_haveToExecuteAxisX && _axisXPositioningNum != 0)
        {
            if(!axisX.OPRComplete && _axisXPositioningNum == 9001)
            {
                axisX.Homing();
            }
            else if(axisX.OPRComplete && _axisXPositioningNum == 9002)
            {
                axisX.Homing();
            }
            else
            {
                axisX.Positioning(manager.positionList[_axisXPositioningNum - 1].x);
            }

            if (axisXReceivedAddress.useDevice)
                MXRequester.Get.AddSetDeviceRequest(axisXReceivedAddress.address, 1);

            _haveToExecuteAxisX = false;
        }

        if (_haveToExecuteAxisY && _axisYPositioningNum != 0)
        {
            if (!axisY.OPRComplete && _axisYPositioningNum == 9001)
            {
                axisY.Homing();
            }
            else if (axisY.OPRComplete && _axisYPositioningNum == 9002)
            {
                axisY.Homing();
            }
            else
            {
                axisY.Positioning(manager.positionList[_axisYPositioningNum - 1].y);
            }

            if (axisYReceivedAddress.useDevice)
                MXRequester.Get.AddSetDeviceRequest(axisYReceivedAddress.address, 1);

            _haveToExecuteAxisY = false;
        }

        if (_haveToExecuteAxisZ && _axisZPositioningNum != 0)
        {
            if (!axisZ.OPRComplete && _axisZPositioningNum == 9001)
            {
                axisZ.Homing();
            }
            else if (axisZ.OPRComplete && _axisZPositioningNum == 9002)
            {
                axisZ.Homing();
            }
            else
            {
                axisZ.Positioning(manager.positionList[_axisZPositioningNum - 1].z);
            }

            if (axisZReceivedAddress.useDevice)
                MXRequester.Get.AddSetDeviceRequest(axisZReceivedAddress.address, 1);

            _haveToExecuteAxisZ = false;
        }


        if(_completedAxisXPositioning && _remainAxisXCompleted < Time.time)
        {
            if (axisXCompletedAddress.useDevice)
                MXRequester.Get.AddSetDeviceRequest(axisXCompletedAddress.address, 0);

            _completedAxisXPositioning = false;
        }

        if (_completedAxisYPositioning && _remainAxisYCompleted < Time.time)
        {
            if (axisYCompletedAddress.useDevice)
                MXRequester.Get.AddSetDeviceRequest(axisYCompletedAddress.address, 0);

            _completedAxisYPositioning = false;
        }
        if (_completedAxisZPositioning && _remainAxisZCompleted < Time.time)
        {
            if (axisZCompletedAddress.useDevice)
                MXRequester.Get.AddSetDeviceRequest(axisZCompletedAddress.address, 0);

            _completedAxisZPositioning = false;
        }
    }

    public void OnCompletedAxisXPositioning()
    {
        _completedAxisXPositioning = true;
        _remainAxisXCompleted = Time.time + feedbackTime;
        if (axisXCompletedAddress.useDevice)
            MXRequester.Get.AddSetDeviceRequest(axisXCompletedAddress.address, 1);
    }
    public void OnCompletedAxisYPositioning()
    {
        _completedAxisYPositioning = true;
        _remainAxisYCompleted = Time.time + feedbackTime;
        if (axisYCompletedAddress.useDevice)
            MXRequester.Get.AddSetDeviceRequest(axisYCompletedAddress.address, 1);
    }
    public void OnCompletedAxisZPositioning()
    {
        _completedAxisZPositioning = true;
        _remainAxisZCompleted = Time.time + feedbackTime;
        if (axisZCompletedAddress.useDevice)
            MXRequester.Get.AddSetDeviceRequest(axisZCompletedAddress.address, 1);
    }
}
