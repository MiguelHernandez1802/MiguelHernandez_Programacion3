using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ObjectPooling : MonoBehaviour
{
    [System.Serializable]
    public struct PoolStruct
    {
        public string name;
        public GameObject prefab;
        public int cantidad;
        public int chanceMin;
        public int chanceMax;
    }

    [SerializeField] private PoolStruct[] objects;
    [SerializeField] private Transform spawnOrigin;
    [SerializeField] private List<Transform> spawns;
    [SerializeField] private List<Transform> usedSpawns;

    [SerializeField] private int maxObjInScene;
    [SerializeField] private int enabledObjects;
    [SerializeField] private float spawnRate;

    [SerializeField] private int minChance;
    [SerializeField] private int maxChance;

    private Queue<GameObject>[] pool;
    private Coroutine spawnObjects;

    private void Awake()
    {
        pool = new Queue<GameObject>[objects.Length];

        for (int i = 0; i < pool.Length; i++)
        {
            pool[i] = new Queue<GameObject>();
        }

        for (int objectIndex = 0; objectIndex < objects.Length; objectIndex++)
        {
            for (int availableObjects = 0; availableObjects < objects[objectIndex].cantidad; availableObjects++)
            {
                GameObject instance = Instantiate(objects[objectIndex].prefab, transform.position, Quaternion.identity);
                instance.name = objects[objectIndex].name;
                instance.tag = objects[objectIndex].name;
                instance.transform.SetParent(transform);
                instance.SetActive(false);
                pool[objectIndex].Enqueue(instance);
            }
        }
    }

    private void Start()
    {
        if (spawnOrigin != null)
        {
            Transform[] spawnsArray = spawnOrigin.GetComponentsInChildren<Transform>();

            foreach (Transform t in spawnsArray)
            {
                if (t != spawnOrigin)
                {
                    spawns.Add(t);
                }
            }
        }

        spawnObjects = StartCoroutine(SpawnObjects());
    }

    private IEnumerator SpawnObjects()
    {
        while (enabledObjects < maxObjInScene)
        {
            yield return new WaitForSeconds(spawnRate);

            int randomObject = Random.Range(minChance, maxChance);
            int selected = GetRandomByChance(randomObject);
            GameObject obj = GetObjectFromPool(selected);

            if (obj != null)
            {
                enabledObjects++;
            }
        }
    }

    private GameObject GetObjectFromPool(int index)
    {
        if (pool[index].Count > 0 && spawns.Count > 0)
        {
            GameObject poolObject = pool[index].Dequeue();
            poolObject.SetActive(true);
            poolObject.transform.position = RandomPosition().position;
            return poolObject;
        }
        return null;
    }

    private int GetRandomByChance(int randomValue)
    {
        for (int index = 0; index < objects.Length; index++)
        {
            if (randomValue >= objects[index].chanceMin && randomValue <= objects[index].chanceMax)
            {
                return index;
            }
        }
        return 0;
    }

    private Transform RandomPosition()
    {
        int randomSpawnPoint = Random.Range(0, spawns.Count);
        Transform randomPos = spawns[randomSpawnPoint];

        usedSpawns.Add(randomPos);
        spawns.Remove(randomPos);

        return randomPos;
    }

    public void ReturnToList(GameObject obj)
    {
        obj.SetActive(false);

        for (int i = 0; i < objects.Length; i++)
        {
            if (objects[i].name == obj.name)
            {
                pool[i].Enqueue(obj);
                break;
            }
        }

        Transform spawnLiberado = null;
        foreach (Transform t in usedSpawns)
        {
            if (Vector3.Distance(t.position, obj.transform.position) < 0.1f)
            {
                spawnLiberado = t;
                break;
            }
        }

        if (spawnLiberado != null)
        {
            spawns.Add(spawnLiberado);
            usedSpawns.Remove(spawnLiberado);
        }

        enabledObjects--;

        if (spawnObjects != null)
        {
            StopCoroutine(spawnObjects);
        }
        spawnObjects = StartCoroutine(SpawnObjects());
    }
}