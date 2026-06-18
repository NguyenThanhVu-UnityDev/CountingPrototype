using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BallSpawner : MonoBehaviour
{
    [SerializeField] GameObject ballPrefab;

    [Header("Spawn Timing")]
    [SerializeField] float spawnInterval = 1f;
    [SerializeField] bool spawnOnStart = true;

    [Header("Spawn Position")]
    [SerializeField] Vector2 spawnPosXRange = new Vector2(-5f, 5f);
    [SerializeField] float spawnPosY = 10f;
    [SerializeField] float spawnPosZ = 0;

    [Header("Pooling")]
    [SerializeField, Tooltip("Initial number of balls to create and keep disabled.")]
    int initialBallCount = 20;
    [SerializeField, Tooltip("List of pooled/spawned balls (for inspection).")]
    List<GameObject> spawnedBalls = new List<GameObject>();

    Coroutine spawnCoroutine;

    private void Awake()
    {
        InitializePool();
    }

    private void OnEnable()
    {
        if (spawnOnStart) StartSpawning();
    }

    private void OnDisable()
    {
        StopSpawning();
    }

    void InitializePool()
    {
        if (ballPrefab == null)
            return;

        if (initialBallCount < 0) initialBallCount = 0;

        // Ensure list is not null
        if (spawnedBalls == null) spawnedBalls = new List<GameObject>();

        // Pre-create instances and deactivate them
        for (int i = 0; i < initialBallCount; i++)
        {
            GameObject newBall = Instantiate(ballPrefab, transform);
            newBall.SetActive(false);
            spawnedBalls.Add(newBall);
        }
    }

    public void StartSpawning()
    {
        if (spawnCoroutine == null) spawnCoroutine = StartCoroutine(SpawnRoutine());
    }

    public void StopSpawning()
    {
        if (spawnCoroutine != null)
        {
            StopCoroutine(spawnCoroutine);
            spawnCoroutine = null;
        }
    }

    IEnumerator SpawnRoutine()
    {
        while (true)
        {
            SpawnBall();
            yield return new WaitForSeconds(Mathf.Max(0.01f, spawnInterval));
        }
    }

    public void SpawnBall()
    {
        if (ballPrefab == null)
        {
            Debug.LogWarning("BallSpawner: ballPrefab is not assigned.");
            return;
        }

        // Try find an inactive pooled ball
        var newBall = TakeBallFromPool();

        // No inactive ball found -> instantiate a new one, add to pool and activate it
        if (newBall == null) 
        { 
            newBall = Instantiate(ballPrefab, transform);
            spawnedBalls.Add(newBall);
            ActivatePooledBall(newBall);
        }
    }

    private GameObject TakeBallFromPool()
    {
        for (int i = 0; i < spawnedBalls.Count; i++)
        {
            GameObject pooled = spawnedBalls[i];
            if (pooled == null) continue;

            if (!pooled.activeInHierarchy)
            {
                ActivatePooledBall(pooled);
                return pooled;
            }
        }
        return null;
    }

    void ActivatePooledBall(GameObject ball)
    {
        float x = Random.Range(spawnPosXRange.x, spawnPosXRange.y);
        Vector3 pos = new Vector3(x, spawnPosY, spawnPosZ);
        ball.transform.position = pos;
        ball.transform.rotation = Quaternion.identity;
        ball.SetActive(true);

        Rigidbody ballRb = ball.GetComponent<Rigidbody>();
        if (ballRb != null)
        {
            ballRb.linearVelocity = Vector3.zero;
            ballRb.angularVelocity = Vector3.zero;
        }
    }
}
