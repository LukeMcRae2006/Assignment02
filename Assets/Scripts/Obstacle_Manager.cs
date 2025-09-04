using System.Collections;
using UnityEngine;

public class Obstacle_Manager : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [SerializeField] private GameObject obstalceObj;
    [SerializeField] private float minDelay = 1f;
    [SerializeField] private float maxDelay = 5f;
    void Start()
    {
        StartCoroutine(Spawn());
    }
    IEnumerator Spawn()
    {
        while (true)
        {
            SpawnObstacle();
            yield return new WaitForSeconds(Random.Range(minDelay, maxDelay));
        }
    }

    //spawn an obstacle method
    void SpawnObstacle()
    {
        float x = Random.Range(-8f, 8f);
        float y = Random.Range(-4f, 4f);
        Vector3 spawnPos = new Vector3(x, y, 0f);
        Instantiate(obstalceObj, spawnPos, Quaternion.identity);
    }
}
