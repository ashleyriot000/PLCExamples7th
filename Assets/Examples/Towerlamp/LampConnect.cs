using System;
using UnityEngine;

public class LampConnect : MXObject
{
    public DeviceAddress lampAddress;
    public LampController controller;

    private void Start()
    {
        if(lampAddress.useDevice)
        {
            MXRequester.Get.AddDeviceAddress(lampAddress.address, OnChangedValue);
        }
    }

    private void OnChangedValue(short data)
    {
        controller.IsOn = data != 0;
    }
}
