using UnityEngine;

public class HumanSpawner : MonoBehaviour
{
    public GameObject humanPrefab;      // drag the Human prefab here
    public float[] lanes = { -7.62f, -5.08f, -2.54f, 0f, 2.54f, 5.08f, 7.62f }; // middle of each lane
    public float spawnY = 6f;           // height humans appear at
    public float spawnInterval = 3f;    // seconds between humans
    public float gravity = 0.5f;          // how fast humans fall
    public float gravityIncrease = 0.025f; // how much faster each new human falls
    public float maxGravity = 1.5f;      // fastest humans can fall
    public float lastSpawnTime = 0f;   // when the last human appeared

    private float timer = 0f;

    void Update()
    {
        timer = timer + Time.deltaTime;

        if (timer >= spawnInterval)
        {
            timer = 0f;
            lastSpawnTime = Time.time;   // remember when this human spawned
            
            int lane = Random.Range(0, lanes.Length); // Pick a random lane

            GameObject newHuman = Instantiate(humanPrefab, new Vector3(lanes[lane], spawnY, 0), Quaternion.identity); // Create the human above that lane

            // Make it fall, a bit faster each time
            newHuman.GetComponent<Rigidbody2D>().gravityScale = gravity;
            gravity = gravity + gravityIncrease;
            if (gravity > maxGravity) { 
                gravity = maxGravity;
            }
           
        }
    }
}