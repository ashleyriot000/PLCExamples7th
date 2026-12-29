using System;
using UnityEngine;

public class ButtonConnector : MXObject
{
    public DeviceAddress runAddress;
    public GameObject target;
    void Start()
    {
        if (runAddress.useDevice)
            MXRequester.Get.AddDeviceAddress(runAddress.address, OnChangedValue);        
    }

    private void OnChangedValue(short obj)
    {
        if (target == null)
            return;

        target.SetActive(obj != 0);
    }
}
