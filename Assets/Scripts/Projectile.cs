using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Projectile : MonoBehaviour
{
    public Vector2 movespeed = new Vector2(5f, 0);
    public int damage = 5;
    public Vector2 knockback=new Vector2 (0, 0);
    public float flytime = 0;
    Rigidbody2D rb;
    private bool hasAdd=false ;
    PlayerController playerController;
    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        playerController=player .GetComponent<PlayerController>();
    }
    // Start is called before the first frame update
    void Start()
    {
        rb.velocity = new Vector2(movespeed.x * transform.localScale.x, movespeed .y );
    }

    // Update is called once per frame
    void Update()
    {
        flytime += Time.deltaTime;
        if(flytime > 1.8)
        {
            Destroy(gameObject);
        }
        if(hasAdd ==false&&playerController .attackLevel!=0)
        {
            damage += playerController .attackLevel;
            hasAdd = true;
        }
 
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        Damageable damageable = collision.GetComponent<Damageable>();
        if (damageable != null)
        {
            Vector2 deliveredKnockBack = transform.localScale.x > 0 ? knockback : new Vector2(-knockback.x, knockback.y);
            bool gotHit = damageable.Hit(damage , deliveredKnockBack);
            if (gotHit)
            {
                Destroy(gameObject);
            }
        }
    }
}
