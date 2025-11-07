using UnityEngine;

public class pipeGenerator : MonoBehaviour
{
    [SerializeField] GameObject pipes;
    [SerializeField] float spawnInterval = 1f;
    private float timer = 0f;

    void Start()
    {
        SpawnPipe(); 
    }

    void Update()
    {
        timer += Time.deltaTime;
        if (timer >= spawnInterval)
        {
            timer = 0f;
            SpawnPipe();
        }
    }

    void SpawnPipe()
    {
        GameObject pipe = Instantiate(
            pipes,
            new Vector2(pipes.transform.position.x, pipes.transform.position.y + Random.Range(-2f, 2f)),
            pipes.transform.rotation
        );
     
    }
}
