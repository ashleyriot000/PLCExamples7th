using NUnit.Framework.Constraints;
using System;
using System.Collections;
using UnityEngine;

public class SignController : MonoBehaviour
{
    public enum SignState
    {
        None,
        Green,
        Yellow,
        Red,
        Max = int.MaxValue
    }

    public SignState state = SignState.Green;
    public LampController red;
    public LampController yellow;
    public LampController green;

    private float _nextTime;
    private int _count;
    #region Update 
    //private void Start()
    //{
    //state = SignState.Green;
    //_nextTime = Time.time + 10f;
    //green.IsOn = true;
    //}

    //void Update()
    //{
    //    switch (state)
    //    {
    //        case SignState.Green:
    //            ProcessGreen();
    //            break;
    //        case SignState.Yellow:
    //            ProcessYellow();
    //            break;
    //        case SignState.Red:
    //            ProcessRed();
    //            break;
    //        default:
    //            break;
    //    }
    //}

    //private void ProcessRed()
    //{
    //    if (_nextTime > Time.time)
    //        return;


    //    state = SignState.Green;
    //    _nextTime = Time.time + 10f;
    //    red.IsOn = false;
    //    green.IsOn = true;
    //}

    //private void ProcessYellow()
    //{
    //    if (_nextTime > Time.time)
    //        return;

    //    _nextTime = Time.time + 1f;
    //    if((yellow.IsOn = !yellow.IsOn) == false)
    //    {
    //        _count++;
    //    }

    //    if(_count >= 5)
    //    {
    //        state = SignState.Red;
    //        _nextTime = Time.time + 10f;
    //        yellow.IsOn = false;
    //        red.IsOn = true;
    //        _count = 0;
    //    }
    //}

    //private void ProcessGreen()
    //{
    //    if (_nextTime > Time.time)
    //        return;

    //    state = SignState.Yellow;
    //    green.IsOn = false;
    //    yellow.IsOn = true;
    //    _nextTime = Time.time + 1f;
    //}
    #endregion


    private void Start()
    {
        StartCoroutine(ProcessSignTower());
    }

    IEnumerator ProcessSignTower()
    {
        //~할때까지 기다려라.
        //yield return new WaitUntil(() => _count > 0);
        //~하는 동안 기다려라.
        //yield return new WaitWhile(() => _count > 0);


        while (true)
        {
            green.IsOn = true;
            yield return new WaitForSeconds(10f);

            green.IsOn = false;

            for (int i = 0; i < 5; ++i)
            {
                yellow.IsOn = true;
                yield return new WaitForSeconds(1f);
                yellow.IsOn = false;
                yield return new WaitForSeconds(1f);
            }

            red.IsOn = true;
            yield return new WaitForSeconds(10f);
            red.IsOn = false;
        }
    }
}