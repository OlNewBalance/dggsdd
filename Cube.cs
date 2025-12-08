using UnityEngine;

public class Cube : MonoBehaviour
{
    [SerializeField] private  float speed;
    void Update()
    {
        transform.Rotate(Vector3.forward, Time.deltaTime * speed);
    }
}
