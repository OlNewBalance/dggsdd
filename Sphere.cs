using UnityEngine;

public class Sphere : MonoBehaviour
{
    public Transform Point1;
    public Transform Point2;
    public float Speed = 1f;

    private float t = 0f;
    private bool movingForward = true;

    void Update()
    {
        t += (movingForward ? 1 : -1) * Time.deltaTime * Speed;
        t = Mathf.Clamp01(t);
        transform.position = Vector3.Lerp(Point1.position, Point2.position, t);
        if (t >= 1f)
            movingForward = false;
        else if (t <= 0f)
            movingForward = true;
    }
}
