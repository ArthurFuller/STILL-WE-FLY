using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.RuleTile.TilingRuleOutput;

public class ParallaxController : MonoBehaviour
{
    [SerializeField] GameObject prefab;
    [SerializeField] float vel;
    [SerializeField] float spawnPosX;
    [SerializeField] float spawnX;
    [SerializeField] float spawnY;
    [SerializeField] float destroyX;
    private bool canSpawn;


    private void Start()
    {
        canSpawn = true;       
    }

    private void Update()
    {
        transform.position += Vector3.left * vel * Time.deltaTime;

        if (transform.position.x <= spawnPosX && canSpawn == true)
        {
            GameObject tempPrefab = Instantiate(prefab);
            tempPrefab.transform.position = new Vector3(spawnX, spawnY, 0.0f);
            canSpawn = false;

        }
        else if (transform.position.x <= destroyX)
        {
            Destroy(this.gameObject);
            canSpawn = true;
        }
    }
}
