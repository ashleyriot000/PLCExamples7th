using System;
using UnityEngine;

public class RodConnector : MXObject
{
    public DeviceAddress forwardAddress;
    public DeviceAddress reverseAddress;
    public RodController controller;

    private void Start()
    {
        if (forwardAddress.useDevice)
            MXRequester.Get.AddDeviceAddress(forwardAddress.address, OnChangedForward);

        if (reverseAddress.useDevice)
            MXRequester.Get.AddDeviceAddress(reverseAddress.address, OnChangedReverse);
    }

    private void OnChangedReverse(short obj)
    {
        controller.IsOnReverse = obj != 0;
    }

    private void OnChangedForward(short obj)
    {
        controller.IsOnForward = obj != 0;
        
    }
}
