using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PipeSpwaner : MonoBehaviour
{   
    public GameObject pipe;
    public float spawnrate = 4;
    private float _spawnrate;
    private float timer = 0;
    public float HeightOffset = 6;
    private float timeAlive;
    [Range(0, 1)] public float speedDecreaseFactor = 0.2f;
    // Start is called before the first frame update
    void Start()
    {
        SpawnPipe();
        ResetFactor();
    }

    // Update is called once per frame
    void Update()
    {
        if (timer < _spawnrate){
            timer = timer + Time.deltaTime;
        }
        else {
            SpawnPipe();
            timer = 0;
        }

        UpdateRate();
    }

    void SpawnPipe(){
        float lowestpoint = transform.position.y - HeightOffset;
        float highestpoint = transform.position.y + HeightOffset;

        Instantiate(pipe, new Vector3(transform.position.x, Random.Range(lowestpoint, highestpoint), 0), transform.rotation);
    }

    private void ResetFactor()
    {
        timeAlive = 1f;
        _spawnrate = spawnrate;
    }

    private void UpdateRate()
    {
        timeAlive += Time.deltaTime;
        _spawnrate = spawnrate / Mathf.Pow(timeAlive, speedDecreaseFactor);
    }
}
