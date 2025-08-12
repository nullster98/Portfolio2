using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
public class EnemySpawner : MonoBehaviour
{
    [SerializeField] private GameObject enemy;
    [SerializeField] private float spawnTime;
    [SerializeField] private float posY;

    private float limitMin_X = 2.85f;
    private float limitMax_X = -2.86f;
    void Start()
    {
        StartCoroutine(SpawnEnemy());
        //GameManager.Instance.isSpawnAble = false;
    }

    // Update is called once per frame
    
    public IEnumerator SpawnEnemy()
    {
        while (GameManager.Instance.isSpawnAble)
        {

            //Debug.Log(GameManager.Instance.enemyList.Count);
            float posX = Random.Range(limitMin_X, limitMax_X);
            Vector3 position = new Vector3(posX, posY, 0);

            GameObject enemyobject = Instantiate(enemy, position, Quaternion.identity);
            
            GameManager.Instance.AddEnemyList(enemyobject);
            //Debug.Log(GameManager.Instance.enemyList.Count + " !!!!!!!!!!!!!!!!");
            yield return new WaitForSeconds(spawnTime);
        }
    }
}
