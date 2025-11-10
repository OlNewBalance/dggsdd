using UnityEngine;

public class Capsule : MonoBehaviour
{
    public float Speed = 2f;
    public Vector3 MinScale = Vector3.one;
    public Vector3 MaxScale = new Vector3(2f, 2f, 2f);

    void Update()
    {
        float t = Mathf.PingPong(Time.time * Speed, 1f);
        transform.localScale = Vector3.Lerp(MinScale, MaxScale, t);
    }
}
