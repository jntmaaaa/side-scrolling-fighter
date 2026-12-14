using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerAttack : MonoBehaviour
{
    [SerializeField]
    private int attackDamage = 10;
    public Vector2 knockback = Vector2.zero;
    public PlayerController player;
    private bool hasAdd = false;
    private bool hasBlood = false;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        Damageable damageable = collision.GetComponent<Damageable>();
        if (damageable != null)
        {
            Vector2 deliveredKnockBack = transform.parent.localScale.x > 0 ? knockback : new Vector2(-knockback.x, knockback.y);
            bool gotHit = damageable.Hit(attackDamage, deliveredKnockBack);


        }

    }
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (hasAdd==false&&player .attackLevel !=0 )
        {
            attackDamage += player.attackLevel;
            hasAdd = true;
        }
        if(player .DrinkBlood &&hasBlood==false )
        {
            hasAdd = false;
            hasBlood = true;
        }
        
    }
}
