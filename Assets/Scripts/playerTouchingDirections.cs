using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class playerTochingDirections : MonoBehaviour
{
    public ContactFilter2D castFilter;
    RaycastHit2D[] groundHits = new RaycastHit2D[5];
    RaycastHit2D[] wallHits = new RaycastHit2D[5];
    RaycastHit2D[] cellingHits = new RaycastHit2D[5];
    public  Collider2D touchingCol;
    private float  time;
    public bool crouch=false;



    public float groundDistance = 0.05f;
    public float wallDistance = 0.2f;
    public float cellingDistance = 0.05f;
    public float canStandDistance = 0.05f;
    [SerializeField]
    private bool _isgrounded;
    public PlayerController player;
    Animator animator;
    private Vector2 wallCheckDirection => gameObject.transform.localScale.x > 0 ? Vector2.right : Vector2.left;
    public bool isGrounded
    {
        get { return _isgrounded; }
        set
        {
            _isgrounded = value;
            animator.SetBool("isGrounded", value);
        }
    }
    private bool _isOnwall;
    public bool IsOnwall
    {
        get { return _isOnwall; }
        set
        {
            _isOnwall = value;
            animator.SetBool("isOnwall", value);
        }
    }
    private bool _isOnCelling;
    public bool IsOnCelling
    {
        get { return _isOnCelling; }
        set
        {
            _isOnCelling = value;
            animator.SetBool("isOnCelling", value);
        }
    }
    // Start is called before the first frame update
    private void Awake()
    {
 
        animator = GetComponent<Animator>();
       
        

    }
    void Start()
    {

    }

    // Update is called once per frame
    void FixedUpdate()
    {


            isGrounded = touchingCol.Cast(Vector2.down, castFilter, groundHits, groundDistance) > 0;
            IsOnwall = touchingCol.Cast(wallCheckDirection, castFilter, wallHits, wallDistance) > 0;

            IsOnCelling = touchingCol.Cast(Vector2.up, castFilter, cellingHits, cellingDistance) > 0;
        if(isGrounded &&IsOnCelling)
        {
            time += Time.deltaTime;
            if(time>0.25)
            {
                animator.SetBool("MustCrouch", true);
                animator.SetBool("canStand", false);
                time = 0;
            }
        }
        else
        {
            if (animator.GetBool("canStand"))
            {
                animator.SetBool("MustCrouch", false);
            }
            
        }
        if((animator .GetBool ("crouch")&&animator .GetBool("isGrounded"))||animator .GetBool ("MustCrouch"))
        {
            crouch = true;
        }
        if (crouch)
        {
            if (touchingCol.Cast(Vector2.up, castFilter, cellingHits, canStandDistance) > 0)
            {
                animator.SetBool("canStand", false);
                animator.SetBool("MustCrouch", true);
            }
            else
            {
                animator.SetBool("canStand", true);
                animator.SetBool("MustCrouch", false);
                crouch = false;
            }
        }

    }
}
