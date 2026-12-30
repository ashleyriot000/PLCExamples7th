using System.Collections.Generic;
using UnityEngine;

public class CubeSpawner : MonoBehaviour
{
    public GameObject[] prefabs;
    public Transform instantSpawnPosition;
    public int[] spawnRates;
    public float startSpawnTime = 2f;
    public float spawnDelay = 5f;

    public List<Rigidbody> triggerList = new List<Rigidbody>();

    private float nextSpawnTime = 0f;
    private int[] _rates;
    private float _passedTime;

    private void OnTriggerEnter(Collider other)
    {
        if (other.attachedRigidbody.isKinematic)
            return;

        if (triggerList.Contains(other.attachedRigidbody))
            return;

        triggerList.Add(other.attachedRigidbody);
    }

    private void OnTriggerExit(Collider other)
    {
        if (!triggerList.Contains(other.attachedRigidbody))
            return;

        triggerList.Remove(other.attachedRigidbody);
        if (triggerList.Count != 0)
            return;

        nextSpawnTime = Time.time + spawnDelay;
    }
    private void Start()
    {
        nextSpawnTime = Time.time + startSpawnTime;
        _rates = new int[prefabs.Length];
        for (int i = 0; i < prefabs.Length; i++)
        {
            if(i ==0 )
            {
                _rates[i] = spawnRates[i];
            }
            else
            {
                _rates[i] = _rates[i-1] + spawnRates[i];
            }
        }

    }

    private void Update()
    {
        _passedTime += Time.deltaTime;
        if (triggerList.Count > 0)
            return;

        if (nextSpawnTime > _passedTime)
            return;

        //랜덤 숫자 뽑기.
        int result = Random.Range(0, _rates[_rates.Length - 1]);
        //가중치 적용해서 뽑기.
        for(int i = 0; i < _rates.Length; i++)
        {
            if(result < _rates[i])
            {
                Instantiate<GameObject>(prefabs[i], transform.position, transform.localRotation);
                nextSpawnTime = _passedTime + spawnDelay;
                break;
            }
        }
    }


    public void InstantSpawn()
    {
        //랜덤 숫자 뽑기.
        int result = Random.Range(0, _rates[_rates.Length - 1]);
        //가중치 적용해서 뽑기.
        for (int i = 0; i < _rates.Length; i++)
        {
            if (result < _rates[i])
            {
                Instantiate<GameObject>(prefabs[i], instantSpawnPosition.position, instantSpawnPosition.localRotation);              
                break;
            }
        }
    }
}
