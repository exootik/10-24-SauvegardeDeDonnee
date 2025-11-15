using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public GameObject skeletonPrefab;
    private List<GameObject> _skeletons;
    public float spawnRadius = 10f;
    public float spawnCenterZ = 85f;

    // Système de Pause
    public GameObject pauseMenuUI;

    int _skeletonCount = 0;

    void Start()
    {
        _skeletons = new List<GameObject>();
        _skeletonCount = Random.Range(75, 100);

        for (int i = 0; i < _skeletonCount; i++)
        {
            SpawnSkeleton();
        }
    }

    void Update()
    {
        if (Keyboard.current.nKey.isPressed)
        {
            int sceneLvl = SceneManager.GetActiveScene().buildIndex;
            if (sceneLvl != 3)
                SceneManager.LoadScene("Stage" + (sceneLvl + 1), LoadSceneMode.Single);
        }
    }

    void SpawnSkeleton()
    {
        Vector3 randomPosition = GetRandomNavMeshPosition();

        GameObject skeleton = Instantiate(skeletonPrefab, randomPosition, Quaternion.identity);
        _skeletons.Add(skeleton);
    }

    Vector3 GetRandomNavMeshPosition()
    {
        Vector3 randomDirection = Random.insideUnitSphere * spawnRadius;
        randomDirection += new Vector3(0, 0, spawnCenterZ);
        randomDirection.y = 80;

        NavMeshHit hit;
        Vector3 finalPosition = Vector3.zero;

        if (NavMesh.SamplePosition(randomDirection, out hit, spawnRadius, NavMesh.AllAreas))
        {
            finalPosition = hit.position;
        }
        else
        {
            finalPosition = new Vector3(Random.Range(-spawnRadius, spawnRadius), 0, spawnCenterZ);
        }

        return finalPosition;
    }
}