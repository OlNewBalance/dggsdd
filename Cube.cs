using UnityEngine;

public class Cube : MonoBehaviour
{
    public float speed;
    void Update()
    {
        transform.Rotate(Vector3.forward, Time.deltaTime * speed);
    }
}
