using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BackgroundRoll : MonoBehaviour
{
    [SerializeField] private Transform target;
    private float scrollRange = 19.2f;//오브젝트간의 차이값
    [SerializeField] private float moveSpeed;

    Vector3 dir = Vector3.down;
    Vector3 oriPos;
    void Start()
    {
        oriPos = target.position;
    }

    // Update is called once per frame
    void Update()
    {
        transform.position += dir * moveSpeed * Time.deltaTime;
        if(transform.position.y <= -scrollRange)
        {
            transform .position = oriPos;
        }
    }
}
