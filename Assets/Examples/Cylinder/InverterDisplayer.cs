using System;
using UnityEngine;
using UnityEngine.UI;

public class InverterDisplayer : MonoBehaviour
{
    public InverterController controller;       //인버터
    public Text hzText;                         //인버터의 주파수 표시기

    public void OnClickSTF()
    {
        controller.IsOnSTF = !controller.IsOnSTF;
    }

    public void OnClickSTR()
    {
        controller.IsOnSTR = !controller.IsOnSTR;
    }

    public void OnClickINC()
    {
        controller.ChangeFrequency(controller.targetHz + 10f);
    }

    public void OnClickDEC()
    {
        controller.ChangeFrequency(controller.targetHz - 10f);
    }

    private void Start()
    {
        if (controller != null)
            controller.onChangedHz.AddListener(DisplayCurrentHz);
    }

    private void DisplayCurrentHz(float hz)
    {
        hzText.text = $"{hz:F1}Hz";
    }
}
