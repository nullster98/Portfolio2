using System.Collections;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    [SerializeField] private float moveSpeed;
    [SerializeField] private Vector3 dir = Vector3.down;
    [SerializeField] private float limitMax_Y = -5f;
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private GameObject particle;

    private CapsuleCollider2D col2D;
    private SpriteRenderer spriteRenderer;
    private void Start()
    {
        col2D = GetComponent<CapsuleCollider2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
    }
    void Update()
    {
        transform.position += dir * moveSpeed * Time.deltaTime;
    }

    // Update is called once per frame
    void LateUpdate()
    {
        if (transform.position.y < limitMax_Y)
        {
            transform.position = new Vector3(transform.position.x, 5, 0);
        }
    }



    public IEnumerator Dead()
    {
        spriteRenderer.enabled = false;
        GameObject vfx = Instantiate(particle, transform.position,Quaternion.identity);
        vfx.transform.parent = transform;
        audioSource.Play();
        col2D.enabled = false;
        moveSpeed = 0;
        yield return new WaitForSeconds(audioSource.clip.length);

        Destroy(this.gameObject);
        GameManager.Instance.count += 1;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.CompareTag("Player"))//collision.tag == "Player"
        {
            GameManager.Instance.Damage(1);
            
            //Destroy(gameObject );
            StartCoroutine(Dead());
        }

    }

}
