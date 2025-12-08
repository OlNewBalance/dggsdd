using UnityEngine;

public class Capsule : MonoBehaviour
{
    [SerializeField] private  float Speed = 2f;
    [SerializeField] private  Vector3 MinScale = Vector3.one;
    [SerializeField] private  Vector3 MaxScale = new Vector3(2f, 2f, 2f);

    void Update()
    {
        float t = Mathf.PingPong(Time.time * Speed, 1f);
        transform.localScale = Vector3.Lerp(MinScale, MaxScale, t);
    }
}
