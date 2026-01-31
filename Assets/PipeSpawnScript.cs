using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PipeSpawnScript : MonoBehaviour
{
    public GameObject pipe;
    public float spawnRate = 2;
    private float timer = 0;
    public float heightOffset = 10;

    // Start is called before the first frame update
    void Start()
    {
        // ini biar kemunculan pipe pertama ga terlalu lama
        spawnPipe(); 
    }

    // Update is called once per frame
    void Update()
    {
        // ini biar kemunculan dari pipenya ada jedanya dari kanan, ga langsung nummpuk semua
        if (timer < spawnRate)
        {
            timer = timer + Time.deltaTime;
        }
        else {
            spawnPipe();
            timer = 0;
        }
    }

    void spawnPipe() {
        // kenapa set kedua ini, kan transform di tengah, ini biar bisa kita stretch pipenya, nambah ke atas berapa, kebawah juga
        float lowestPoint = transform.position.y - heightOffset;
        float highestPoint = transform.position.y + heightOffset;

        Instantiate(pipe, new Vector3(transform.position.x, Random.Range(lowestPoint, highestPoint), 0), transform.rotation);
        //Instantiate(pipe, transform.position, transform.rotation);
    }
}
