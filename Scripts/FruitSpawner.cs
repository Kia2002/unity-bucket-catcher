using System.Collections;
using UnityEngine;

public class FruitSpawner : MonoBehaviour
{
    public GameObject Fruit;
    public GameObject Banana;
    public GameObject RottenFruit;
    public GameObject Bomb;
    public GameObject ShieldPrefab;

    private float spawnTime = 2f;
    private float minSpawnTime = 0.5f;
    private float timeDecreaseRate = 0.005f;

    private Coroutine spawnCoroutine;

    public void StartSpawning()
    {
        spawnCoroutine = StartCoroutine(Spawn());
    }

    public void StopSpawning()
    {
        if (spawnCoroutine != null)
        {
            StopCoroutine(spawnCoroutine);
            spawnCoroutine = null;
        }
    }

    private IEnumerator Spawn()
    {
        while (true)
        {
            Vector3 spawnPosition = new Vector3(Random.Range(-8f, 8f), 20f, Random.Range(-8f, 8f));

            GameObject toSpawn;
            float rand = Random.value;

            if (rand < 0.10f)
                toSpawn = ShieldPrefab;
            else if (rand < 0.25f)
                toSpawn = Bomb;
            else if (rand < 0.40f)
                toSpawn = RottenFruit;
            else if (rand < 0.50f)
                toSpawn = Banana; 
            else
                toSpawn = Fruit;

            Instantiate(toSpawn, spawnPosition, Quaternion.identity);

            yield return new WaitForSeconds(spawnTime);

            if (spawnTime > minSpawnTime)
                spawnTime -= timeDecreaseRate;

            Debug.Log("Spawnujem: " + toSpawn.name + " | spawnTime = " + spawnTime);
        }
    }
}
