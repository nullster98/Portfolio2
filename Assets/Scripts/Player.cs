using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class Player : MonoBehaviour
{
    [Header("Move")]
    [SerializeField] private float moveSpeed;

    [Header("Limit")]
    private float limitMax_X = 2.85f;
    private float limitMin_X = -2.85f;
    private float limitMax_Y = 4.5f;
    private float limitMin_Y = -4.5f;

    [Header("Bullet")]
    [SerializeField] private GameObject bullet;
    [SerializeField] private float delayTime = 0.3f;
    float timer = 0f;

    [Header("AutoBullet")]
    [SerializeField] private GameObject autoBullet;
    [SerializeField] private float autoDelayTime = 0.3f;
    float autoTimer = 0f;


    void Start()
    {

    }

    
    void Update()
    {
        Movement();
        Shot();
        AutoShot();
    }

    private void LateUpdate()
    {
        /*
          if (transform.position.x > limitMax_X)
        {
            transform.position = new Vector3(limitMax_X, transform.position.y, 0);
        }

        if (transform.position.x < limitMin_X)
        {
            transform.position = new Vector3(limitMin_X, transform.position.y, 0);
        }

        if (transform.position.y > limitMax_Y)
        {
            transform.position = new Vector3(transform.position.x, limitMax_Y, 0);
        }
        if (transform.position.y < limitMin_Y)
        {
            transform.position = new Vector3(transform.position.x, limitMin_Y, 0);
        }

        밑의 코드는 위의 코드를 아래 한줄로 축약함
        Mathf.Clamp 는 최대값 최소값을 정해주는 함수
         */
        transform.position = new Vector3(Mathf.Clamp(transform.position.x, limitMin_X, limitMax_X), Mathf.Clamp(transform.position.y, limitMin_Y, limitMax_Y), 0);
    }

    void Movement()
    {
        float x = Input.GetAxisRaw("Horizontal"); // -1,0,1
        //float x = Input.GexAxis -> 좀 더 부드럽게 -1~0~1;
        float y = Input.GetAxisRaw("Vertical");

        Vector3 move = new Vector3(x, y, 0);

        transform.position += move * moveSpeed * Time.deltaTime;

        
    }

    void Shot()
    {
        if (Input.GetKey(KeyCode.Space))
        {
            timer += Time.deltaTime;
            if (timer > delayTime)
            {
                Instantiate(bullet, transform.position, Quaternion.identity);
                timer = 0f;
            }
        }

        
    }

    void AutoShot()
    {
        autoTimer += Time.deltaTime;
        if( autoTimer > autoDelayTime)
        {
            Instantiate(autoBullet,new Vector3 (transform.position.x - 0.5f, transform.position.y, transform.position.z), Quaternion.identity);
            Instantiate(autoBullet,new Vector3 (transform.position.x + 0.5f, transform.position.y, transform.position.z), Quaternion.identity);
            autoTimer = 0f;
        }

    }
}
