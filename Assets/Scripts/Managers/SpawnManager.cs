using UnityEngine;
using System.Collections;

public class SpawnManager : MonoBehaviour
{
    private GameManager gameManager;

    [SerializeField] private GameObject[] breadPrefabs;
    [SerializeField] private float timeBetweenSpawnsMin = 0.5f, timeBetweenSpawnsMax = 3;
    [SerializeField] private int numberOfSpawns;
    [SerializeField] private float 
        spawnPointMin = .44f, 
        spawnPointMax = 5f;

    private void Start()
    {
        gameManager = GameObject.Find("Game Manager").GetComponent<GameManager>();
    }

    public void StartWave(int difficulty)
    {
        timeBetweenSpawnsMin /= difficulty;
        timeBetweenSpawnsMax /= difficulty;
        StartCoroutine(SpawnWave());
        /*score = 0;
        UpdateScore(0);
        titleScreen.SetActive(false);*/
    }

    IEnumerator SpawnWave()
    {
        int i = 0;
        while (gameManager.IsGameActive() && i < numberOfSpawns)
        {
            yield return new WaitForSeconds(Random.Range(timeBetweenSpawnsMin, timeBetweenSpawnsMax));
            int index = Random.Range(0, breadPrefabs.Length);
            float random = Random.Range(spawnPointMin, spawnPointMax);
            Vector3 spawnPoint = new Vector3(-9.25f, random, -2f);
            Instantiate(breadPrefabs[index], spawnPoint, breadPrefabs[index].transform.rotation);
            i++;
        }
    }

}
