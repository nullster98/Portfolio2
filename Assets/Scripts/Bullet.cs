using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bullet : MonoBehaviour
{
    [SerializeField] private float moveSpeed;
    [SerializeField] private Vector3 dir = Vector3.up;
    [SerializeField] private float limitMax_Y = 5f;
    int count = 0;
    
    void Start()
    {
       
    }

    // Update is called once per frame
    void Update()
    {
        transform.position += dir * moveSpeed * Time.deltaTime;
    
    }

    private void LateUpdate()
    {
        if (transform.position.y > limitMax_Y)
        {
            Destroy(gameObject);
        }
    }



    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.CompareTag("Enemy"))
        {
            GameManager.Instance.SetScore(1);
            //Debug.Log("코루틴 시작");
            GameManager.Instance.StartEnemyDeadCoroutine(collision.GetComponent<Enemy>());
            //Destroy(collision.gameObject);
            Destroy(gameObject);
            ++count;
            Debug.Log(count);
            if(count == GameManager.Instance.enemyList.Count)
            {
                GameManager.Instance.LevelUp();
            }
            
        }
    }
}
