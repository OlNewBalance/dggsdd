using System;
using Unity.VisualScripting;
using UnityEngine;

public class Moon : MonoBehaviour
{
    private bool ItsPointA = false;
    private bool ItsPointB = false;
    private bool ItsPointC = false;
    private bool ItsPointD = false;
    private Transform fromPoint;
    private Transform toPoint;
    private float t = 0f;
    
    [SerializeField] private float rotationSpeed;
    [SerializeField] private float flySpeed;
    [SerializeField] private Transform PointA;
    [SerializeField] private Transform PointB;
    [SerializeField] private Transform PointC;
    [SerializeField] private Transform PointD;

    void Start()
    {
        fromPoint = PointA;
        toPoint = PointB;
    }
    
    void Update()
    {
        transform.Rotate(0, rotationSpeed * Time.deltaTime, 0);
        
        t += Time.deltaTime * flySpeed;
        transform.position = Vector3.Slerp(fromPoint.position, toPoint.position, t);
        
        if (t >= 1f)
        {
            t = 0f;

            if (fromPoint == PointA)
            {
                fromPoint = PointB;
                toPoint = PointC;
            }
            else if (fromPoint == PointB)
            {
                fromPoint = PointC;
                toPoint = PointD;
            }
            else if (fromPoint == PointC)
            {
                fromPoint = PointD;
                toPoint = PointA;
            }
            else if (fromPoint == PointD)
            {
                fromPoint = PointA;
                toPoint = PointB;
            }
        }
    }
}


