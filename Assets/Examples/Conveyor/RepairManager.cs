using System.Collections.Generic;
using UnityEngine;

public class RepairManager : MonoBehaviour
{
    public List<Rigidbody> triggerList = new List<Rigidbody>();
    public Vector3 repairPosition;

    private void OnTriggerEnter(Collider other)
    {
        triggerList.Add(other.attachedRigidbody);
    }

    private void OnTriggerExit(Collider other)
    {
        triggerList.Remove(other.attachedRigidbody);
    }

    public void Repair()
    {
        foreach(var rb in triggerList)
        {
            rb.MovePosition(repairPosition);
        }
    }

}
