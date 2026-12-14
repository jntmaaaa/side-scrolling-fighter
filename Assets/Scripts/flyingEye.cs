using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class flyingEye : MonoBehaviour
{
    public DetectionZone biteDetectionZone;
    public  PlayerController player;
    public int addscore;
    public bool scored=false;
    Animator animator;
    public Rigidbody2D rb;
    public bool _hasTarget = false;
    public List<Transform> waypoints;
    public float flyspeed = 5f;
    public Damageable dam;
    int waypointNum = 0;
    Transform nextWaypoint;
    public float waypointReachedDistance = 0.1f;
    public DetectionZone  deathCollider;
    public int experience = 0;
    public bool HasTarget
    {
        get { return _hasTarget; }
        set
        {
            _hasTarget = value;
            animator.SetBool("hasTarget", value);
        }
    }
    public bool CanMove
    {
        get
        {
            return animator.GetBool("canMove");
        }
    }
    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        animator= GetComponent<Animator>();
        dam = GetComponent<Damageable>();
    }
    // Start is called before the first frame update
    void Start()
    {
        nextWaypoint = waypoints[waypointNum];
    }

    // Update is called once per frame
    void Update()
    {
        HasTarget =biteDetectionZone.detectedColliders.Count > 0;
        if (dam.Health <= 0 && scored == false)
        {
            player.Experience += experience;
            player.score += addscore;
            scored = true;

        }
    }
    private void FixedUpdate()
    {
        if(dam.isLive)
        {
            if (CanMove )
            {
                Flight();
            }else
            {
                rb.velocity =Vector3.zero;
            }
        }
        else
        {
            if (deathCollider.detectedColliders.Count > 0)
            {
                animator.SetBool("destroy", true);
            }
        }
    }
    private void Flight()
    {
        Vector2 directionToWaypoint=(nextWaypoint .position-transform .position).normalized;
        float distance=Vector2 .Distance (nextWaypoint .position ,transform .position);
        rb.velocity = directionToWaypoint * flyspeed;
        updateDirection();
        if(distance <=waypointReachedDistance )
        {
            waypointNum++;
            if(waypointNum >=waypoints.Count )
            {
                waypointNum= 0;
            }
            nextWaypoint = waypoints[waypointNum];
        }
    }
    private void updateDirection()
    {
        Vector3 locScal=transform .localScale;
        if(transform .localScale.x> 0 )
        {
            if (rb.velocity .x<0)
            {
                transform.localScale = new Vector3(-1 * locScal.x, locScal.y, locScal.z);
            }
            
        }
        else
        {
            if (rb.velocity.x > 0)
            {
                transform.localScale = new Vector3(-1 * locScal.x, locScal.y, locScal.z);
            }
        }
    }
    public  void Ondeath()
    {
        rb.gravityScale = 2f;
        rb.velocity = new Vector2(0, rb.velocity.y);
        deathCollider.enabled = true;
       
    }
   
}
