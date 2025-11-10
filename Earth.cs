using UnityEngine;

public class Earth : MonoBehaviour
{
    public float speed;
    void Start()
    {
        
    }
    void Update()
    {
        transform.Rotate(Vector3.up, Time.deltaTime * speed);
    }
}
