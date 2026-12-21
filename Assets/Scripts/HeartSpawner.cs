using UnityEngine;

public class HeartSpawner : MonoBehaviour
{
    public GameObject heartPrefab;   
    public float[] lanes = { -7.62f, -5.08f, -2.54f, 0f, 2.54f, 5.08f, 7.62f }; //creating lanes
    public float spawnY = 6f;

    // Heart walls
    public float wallInterval = 8f;        
    public float minWallInterval = 5f;     
    public float wallGravity = 0.4f;       

    public HumanSpawner humanSpawner;      
    public float gapAfterHuman = 0.3f;    

    private float wallTimer = 0f;

    void Update()
    {
        wallTimer = wallTimer + Time.deltaTime;

        // Time for a wall?
        if (wallTimer >= wallInterval && Time.time - humanSpawner.lastSpawnTime > gapAfterHuman)
        {
            wallTimer = 0f;
            SpawnWall();

            // Walls come a bit more often next time
            wallInterval = wallInterval - 0.25f;

            if (wallInterval < minWallInterval) { wallInterval = minWallInterval; }
        }
    }

    void SpawnWall()
    {
        int gap = Random.Range(0, lanes.Length);   // pick the empty lane

        for (int i = 0; i < lanes.Length; i++)
        {
            if (i != gap)   // fill every lane except the gap
            {
                SpawnHeart(lanes[i]);
            }
        }
    }

    void SpawnHeart(float x)
    {
        GameObject heart = Instantiate(heartPrefab, new Vector3(x, spawnY, 0), Quaternion.identity);
        heart.GetComponent<Rigidbody2D>().gravityScale = wallGravity;
    }
}