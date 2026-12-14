using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

[RequireComponent (typeof (Rigidbody2D),typeof (TochingDirections ),typeof (Damageable ))]
public class Knight : MonoBehaviour
{
    public PlayerController player;
    // Start is called before the first frame update
    Animator animator;
    public float maxSpeed = 3f;
    public float walkspeed = 3f;
    TochingDirections td;
    public Rigidbody2D rb;
    public float walkStopRate = 0.06f;
    public DetectionZone attackZone;
    public Damageable damageable;
    public int experience = 0;
    public bool hasExperienced = false;
    public enum WalkableDirection { Right,Left}
    private WalkableDirection _walkdirection;
    private Vector2 walkDirectionVector = Vector2.right  ;
    public DetectionZone cliff;
    public int addscore;
    public bool scored=false;
    public WalkableDirection Walkdirection
    {
        get { return _walkdirection; }
        set { 
            if(_walkdirection!= value )
            {
                gameObject.transform.localScale = new Vector2(gameObject.transform.localScale.x * -1, gameObject.transform.localScale.y);
                if(value == WalkableDirection.Right )
                {
                    walkDirectionVector = Vector2.right;
                }
                else if(value == WalkableDirection.Left)
                {
                    walkDirectionVector= Vector2.left;
                }
                
            }
            _walkdirection = value; }
    }
    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        td= GetComponent<TochingDirections>();
        animator = GetComponent<Animator>();
        damageable = GetComponent<Damageable>();
    }
    private void FlipDirection()
    {
        if(Walkdirection==WalkableDirection.Right)
        {
            Walkdirection=WalkableDirection.Left;
        }
        else if(Walkdirection==WalkableDirection.Left)
        {
            Walkdirection=WalkableDirection.Right;
        }
        else
        {
            Debug.LogError("·¢Éú´íÎó");
        }
    }
    private void FixedUpdate()
    {
        if (damageable.Health <= 0 && scored == false)
        {
            player.Experience += experience;
            player.score += addscore;
            scored = true;

        }
        if (td.IsOnwall&&td.isGrounded )
        {
            FlipDirection ();
        }
      
        if(!damageable .lockVelocity)
        {
            if (CanMove&&td.isGrounded)
            {
                rb.velocity = new Vector2(Mathf .Clamp (rb.velocity .x+(walkspeed*walkDirectionVector.x*Time .deltaTime ),-maxSpeed ,maxSpeed ),rb.velocity.y );
            }
            else
            {
                rb.velocity = new Vector2(Mathf.Lerp(rb.velocity.x, 0, walkStopRate), rb.velocity.y);
            }
        }
       
    }
    void Start()
    {
        
    }
    
    public float AttackcoolDown
    {
        get { return animator.GetFloat("attackCoolDown"); }
        set
        {
            animator.SetFloat("attackCoolDown",Mathf .Max (value ,0) );
        }
    }
    public bool _hasTarget = false;
    public bool HasTarget
    {
        get { return _hasTarget; }
        set
        {
            _hasTarget = value;
            animator.SetBool("hasTarget",value );
        }
    }
    // Update is called once per frame
    void Update()
    {
        HasTarget =attackZone .detectedColliders.Count > 0;
        AttackcoolDown-=Time .deltaTime;
       
    }
 
    public bool CanMove
    {
        get
        {
            return animator.GetBool("canMove");
        }
    }
    public void OnHit (int damage,Vector2 knockback)
    {
        rb.velocity = new Vector2(knockback.x, rb.velocity.y + knockback.y);

    }
    public void OnCliffDetected()
    {
        if(td.isGrounded)
        {
            FlipDirection();
        }
    }
}
