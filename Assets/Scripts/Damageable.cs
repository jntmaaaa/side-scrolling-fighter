using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

public class Damageable : MonoBehaviour
{
    PlayerController playerController;
    public UnityEvent damageableDeath;
    public UnityEvent<int, int> healthChanged;
    public bool isHit
    {
        get
        {
           return  animator.GetBool("isHit");
        }
        set
        {
            animator.SetBool("isHit", value);
        }
    }
    public UnityEvent<int, Vector2> damageableHit;
    Animator animator;
    [SerializeField]
    private  int  _maxHealth=100;
    public int  MaxHealth
    {
        get { return _maxHealth; }
        set { _maxHealth = value; }
    }
    [SerializeField]
    private int _health =100;
    public int  Health
    { get { return _health; } set { _health = value;
            healthChanged?.Invoke(_health, MaxHealth);
            if (_health <=0)
            {
                isLive = false;

            }
        } }
    [SerializeField ]
    private bool  _isLive=true ;
    public bool isLive
    {
        get { return _isLive; }
        set {
            _isLive = value;
            animator.SetBool("isAlive", value);
            if(value ==false )
            {
                damageableDeath.Invoke();
            }
        }
    }
    [SerializeField]
    private bool isInvincible=false ;
    private void Awake()
    {
        animator = GetComponent<Animator>();
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        playerController = player.GetComponent<PlayerController>();
    }

    public bool  Hit(int damage,Vector2 knockback)
    {
        if(isLive &&!isInvincible)
        {
            lockVelocity = true;
            isInvincible = true;
            Health-= damage;
            animator.SetTrigger("hit");
            damageableHit?.Invoke (damage, knockback);
            isHit = true;
            if(gameObject .tag =="Player")
            {
                CharacterEvents.PlayerDamaged .Invoke(gameObject, damage);
            }
            if(gameObject .tag =="Enemy")
            {
                CharacterEvents.EnemyDamaged .Invoke(gameObject, damage);
                if (playerController.DrinkBlood)
                {
                    playerController.damageable.Heal(10);
                }
            }
            return true;
        }
        return false;
    }
    public bool lockVelocity
    {
        get
        {
            return animator.GetBool("lockVelocity");
        }
        set
        {
            animator.SetBool("lockVelocity", value);
        }
    }
    // Start is called before the first frame update
    void Start()
    {
        
    }
    private float timeSinceHit=0;
    public float wudiTime = 0.5f;

    // Update is called once per frame
    void Update()
    {
       
        if(isInvincible)
        {
            if (timeSinceHit > wudiTime )
            {
                isInvincible = false;
                timeSinceHit = 0;
            }
            timeSinceHit += Time.deltaTime;

        }

    }
    public bool Heal(int healthRestore)
    {
        if (isLive&&Health<MaxHealth )
        {
            int heal = Health;
            Health =Mathf.Min(Health +healthRestore , MaxHealth);
            CharacterEvents.characterHealed(gameObject, Health -heal );
            return true;
        }
        return false;
    }
}
