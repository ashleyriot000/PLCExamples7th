using UnityEngine;
using UnityEngine.Events;

public class RollerConveyorConnector : MonoBehaviour
{
    public DeviceAddress forwardAddress = new DeviceAddress("컨베이어 정회전 신호");
    public DeviceAddress reverseAddress = new DeviceAddress("컨베이어 역회전 신호");

    public RollerConveyorController controller;

    public UnityEvent<bool> onChangedForward;
    public UnityEvent<bool> onChangedReverse;

    private void Start()
    {
        if (controller == null)
            controller = GetComponent<RollerConveyorController>();

        if (forwardAddress.useDevice)
            MXRequester.Get.AddDeviceAddress(forwardAddress.address, OnChangedForward);

        if (reverseAddress.useDevice)
            MXRequester.Get.AddDeviceAddress(reverseAddress.address, OnChangedReverse);
    }

    private void OnChangedForward(short obj)
    {
        controller.IsOnForward = obj != 0;
        onChangedForward?.Invoke(obj != 0);
    }

    private void OnChangedReverse(short obj)
    {
        controller.IsOnReverse = obj != 0;
        onChangedReverse?.Invoke(obj != 0);
    }
}
