using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Attack : MonoBehaviour
{
    [SerializeField]
    private int attackDamage = 10;
    public Vector2 knockback = Vector2.zero;
    PlayerController playerController;
    private bool hasAdd = false;
    private void Awake()
    { 
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        playerController = player.GetComponent<PlayerController>();
    }
    void Update()
    {
        if (hasAdd == false && playerController.defend != 0 )
        {
            attackDamage -= playerController.defend;
            hasAdd = true;
        }

    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        Damageable damageable = collision.GetComponent<Damageable>();
        if (damageable != null)
        {
            Vector2 deliveredKnockBack=transform .parent .localScale .x>0?knockback :new Vector2 (-knockback.x, knockback.y);
            bool gotHit= damageable.Hit(attackDamage,deliveredKnockBack  );
            
           
        }

    }
}
