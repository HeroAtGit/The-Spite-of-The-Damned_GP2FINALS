using UnityEngine;

public class SingleSpawner : MonoBehaviour
{
    [SerializeField] private GameObject objPrefab;
    public float obstacleSpeed = 1f;
    private float timeTimeUntilObstacleSpawn;

    void awake()
    {
        Spawn();
    }

    void Start()
    {
        Spawn();
    }


    void Spawn()
    {
        GameObject obstacleToSpawn = objPrefab;

        GameObject spawnedObstacle = Instantiate(obstacleToSpawn, transform.position, Quaternion.identity);

        Rigidbody2D obstacleRB = spawnedObstacle.GetComponent<Rigidbody2D>();
        obstacleRB.linearVelocity = Vector2.left * obstacleSpeed;

    }
}
