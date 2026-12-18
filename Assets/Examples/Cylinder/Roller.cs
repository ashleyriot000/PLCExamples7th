using System.Collections.Generic;
using UnityEngine;

public class Roller : MonoBehaviour
{
    public List<Rigidbody> triggerList = new List<Rigidbody>();
    public Vector3 forward;
    public float rollingSpeed;

    private void FixedUpdate()
    {
        foreach(Rigidbody r in triggerList)
        {
            r.MovePosition(r.position + forward * rollingSpeed * Time.fixedDeltaTime);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (triggerList.Contains(other.attachedRigidbody))
            return;

        triggerList.Add(other.attachedRigidbody);
    }

    private void OnTriggerExit(Collider other)
    {
        if (!triggerList.Contains(other.attachedRigidbody))
            return;

        triggerList.Remove(other.attachedRigidbody);
    }

}
