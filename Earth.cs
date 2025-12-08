using UnityEngine;

public class Earth : MonoBehaviour
{
    [SerializeField] private float speed;
    void Update()
    {
        transform.Rotate(Vector3.up, Time.deltaTime * speed);
    }
}
