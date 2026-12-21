using System;
using UnityEngine;

public class RollerConveyorManager : MonoBehaviour
{
    public OpticalSensor[] sensors;
    public RollerConveyorController[] controllers;

    private bool[] _detectedList;
    private void Awake()
    {
        int count = sensors.Length;
        for (int i = 0; i < count; ++i)
        {
            int index = i;
            sensors[i].onChangeDetected.AddListener((x) => ChangeDetectedState(index, x));
        }

        _detectedList = new bool[count];
    }

    private void ChangeDetectedState(int index, bool detected)
    {
        _detectedList[index] = detected;
        int lastIndex = controllers.Length - 1;

        for (int i = 0; i < lastIndex; ++i)
        {
            controllers[i].IsOnReverse = _detectedList[i] && !_detectedList[i + 1];
        }

        controllers[lastIndex].IsOnReverse = !_detectedList[lastIndex];
    }
}
