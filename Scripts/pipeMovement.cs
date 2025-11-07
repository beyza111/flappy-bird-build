using UnityEngine;

public class pipeMovement : MonoBehaviour
{
    public float speed = 2f;
    void Update()
    {
        transform.position += Vector3.left * speed * Time.deltaTime;
    }
}
