using System.Collections;
using System.Collections.Generic;
using UnityEditor.Rendering;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(Rigidbody2D), typeof(playerTochingDirections),typeof (Damageable ))]
public class PlayerController : MonoBehaviour
{
    public UnityEvent<int, int> ExperienceChanged;
    float time = 0;
    public  Rigidbody2D rb;
    Animator animator;
    public float walkSpeed = 5f;
    public float runSpeed = 9f;
    public float jumpImpuse = 50f;
    public float airwalkspeed = 5f;
    public  Damageable damageable;
    public  bool slide = false;
    public bool crouch;
    public float slidespeed = 12f;
    public float crouchSpeed = 3f;
    public int face = 1;

    public int MaxExperience = 50;
    private int _experience = 0;
    public int Experience
    {
        get { return _experience; }
        set
        {
            _experience = value;
            ExperienceChanged?.Invoke(_experience, MaxExperience);
        }
    }
    public int level = 1;
    public int attackLevel = 0;
    public bool DrinkBlood=false;
    public int defend = 0;
    public void improve()
    {
        if (level == 1)
        {
            level = 2;
            attackLevel = 5;
            CharacterEvents.GetLevel(gameObject, "Level improve,Cause Damage Improve");
        }
        else if (level == 2)
        {
            level = 3;
            damageable.MaxHealth += 50;
            damageable .Health+= 50;
            CharacterEvents.GetLevel(gameObject, "Level improve,MaxHealth Improve");
        }
        else if(level ==3)
        {
            level = 4;
            DrinkBlood = true;
            attackLevel = 10;
            CharacterEvents.GetLevel(gameObject, "Level improve,You Can DrinkBlood");
        }
        else if(level ==4)
        {
            level = 5;
            defend += 10;
            CharacterEvents.GetLevel(gameObject, "Level improve,Defend Improve");
        }
       
    }




    playerTochingDirections td;

    public  int _score = 0;
    public   int score
    {
        get
        {
            return _score;
        }
        set
        {
            _score = value;
            damageable .healthChanged?.Invoke(damageable .Health,damageable . MaxHealth);
            PlayerPrefs.SetInt("score", _score);

        }
    }
    public bool lockVelocity
    {
        get
        {
           return  animator.GetBool("lockVelocity");
        }
        set
        {
            animator.SetBool("lockVelocity", value);
        }
    }
    public bool CanMove
    {
        get
        {
            return animator.GetBool("canMove");
        }
    }
    public bool IsAlive
    {
        get { return animator.GetBool("isAlive"); }
    }
    public float  speed;
    public float CurrentMoveSpeed
    {
        get
        {  
            if(CanMove )
            {
                if ((IsMoving||slide)  && !td.IsOnwall)
                {
                    if (td.isGrounded)
                    {
                        if (IsRunning&&!slide )
                        {
                            return runSpeed;
                        }
                        else if(slide )
                        {
                            return slidespeed;
                        }
                        else if(crouch )
                        {
                            return crouchSpeed;
                        }
                        else
                        {
                            return walkSpeed;
                        }
                    }
                    else
                    {
                        return airwalkspeed;
                    }

                }
                else
                {
                    return 0;
                }
            }
            
            else
            {
                return 0;
            }
        }

    }
    Vector2 moveInput;
    [SerializeField ]
    private bool _isMoving = false;
    public bool IsMoving { get
        { 
            return _isMoving;
        }
         private set
        {
            _isMoving = value;
            animator.SetBool("IsMoving", value);
        }
    }
    [SerializeField]
    private bool _isRunning = false;
    public bool IsRunning { get
        {
            return _isRunning;
        } 
        set
        {
            _isRunning = value;
            animator.SetBool("IsRunning", value);
        }
    }
    public bool _isFacingRight = true;

    public bool IsFacingRight { get { 
        return _isFacingRight;
        } private set { 
            if(_isFacingRight !=value )
            {
                transform.localScale *=new Vector2(-1,1);
            }
            _isFacingRight = value;

        } }

    private void Awake()
    {
        rb= GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        td = GetComponent<playerTochingDirections>();
        damageable =GetComponent<Damageable>();
        score = 0;
    }
    // Start is called before the first frame update
    void Start()
    {
      
    }
    //private   float experienceTime = 0f;
    //private  float saveTime = 0;
    //private float waitTime= 0f;
    //public  bool canSee = true;
    // Update is called once per frame
    void Update()
    {

        speed = CurrentMoveSpeed;
        
        if (damageable . Health <= 0)
        {
            
            time += Time.deltaTime;
            PlayerPrefs.SetString("final", "Defeat");
            if (time > 2f)
            {
                SceneManager.LoadScene("QuitScene");

            }
        }
        //if(canSee ==false)
        //{
        //    experienceTime += Time.deltaTime;
        //    if (experienceTime > 3f)
        //    {
        //        canSee = true;
        //        experienceTime = 0;
        //    }
        //}
        //if(Experience>=MaxExperience )
        //{
        //    if(canSee)
        //    {
        //        Experience -= MaxExperience;
        //        improve();
        //        canSee = false;

        //    }
        //    else
        //    {
        //        if(saveTime == 0)
        //        {
        //            saveTime = experienceTime;
        //        }
                
        //        waitTime += Time.deltaTime;
        //        if(waitTime >4-saveTime  )
        //        {
        //            Experience -= MaxExperience;
        //            improve();
        //            waitTime = 0;
        //            saveTime = 0;
        //            canSee = false;
        //        }
        //    }


            
        //}
        if(Experience >= MaxExperience)
        {
            Experience -= MaxExperience;
            improve();
        }


        GameObject enemy = GameObject.FindGameObjectWithTag("Enemy");
        if (enemy == null)
        {
            PlayerPrefs.SetString("final", "Victory");
            time += Time.deltaTime;
            if (time > 2f)
            {
                SceneManager.LoadScene("QuitScene");

            }
        }

    }
    public void OnMove(InputAction.CallbackContext context)
    {
        moveInput =context .ReadValue <Vector2 >();
        if(IsAlive )
        {
            if (!slide)
            {
                IsMoving = moveInput != Vector2.zero;
                SetFacingDirection(moveInput);
            }

        }
        else
        {
            IsMoving = false;
        }
        
    }
    private void SetFacingDirection(Vector2 moveInput)
    {
        if(moveInput .x>0&&!IsFacingRight)
        {
            IsFacingRight = true;
            face = 1;
        }
        else if(moveInput .x<0&&IsFacingRight )
        {
            IsFacingRight = false;
            face = -1;
        }
    }

    private void FixedUpdate()
    {
        if (Input.GetKey(KeyCode.S) && td.isGrounded && IsRunning == false&&animator .GetBool ("IsAttack")==false )
        {
            animator.SetBool("crouch", true);
            crouch = true;
            rb.velocity = new Vector2(moveInput.x * CurrentMoveSpeed, rb.velocity.y);
        }

        else if (Input.GetKey(KeyCode.S) && td.isGrounded && IsRunning && animator.GetBool("crouch")==false )
        {
            animator.SetBool("slide", true);
            slide = true;
            rb.velocity = new Vector2(face * CurrentMoveSpeed, rb.velocity.y);

        }

        else if (animator.GetBool("MustCrouch"))
        {
            animator.SetBool("crouch", true);
            crouch = true;
            rb.velocity = new Vector2(moveInput.x * CurrentMoveSpeed, rb.velocity.y);
        }
        else
        {
            animator.SetBool("slide", false );
            slide = false;
            animator.SetBool("crouch", false);
            crouch = false;
            if (!lockVelocity)
            {
                rb.velocity = new Vector2(moveInput.x * CurrentMoveSpeed, rb.velocity.y);
            }
        }
        
        
        animator.SetFloat("yVelocity", rb.velocity.y);
        if(closeAttck)
        {
            attackTime += Time.deltaTime;
            if (attackTime > 0.9f)
            {
                rb.gravityScale = 2f;
                animator.SetBool("IsAttack", false);
                closeAttck = false;
                attackTime= 0;
            }
        }
        else
        {
            attackTime = 0;
        }
    }
    public void OnRun(InputAction.CallbackContext context)
    {
        if(td.isGrounded&& animator.GetBool("crouch") == false&&animator .GetBool ("IsAttack")==false)
        {
            if (context.started)
            {

                IsRunning = true;
  
                

            }
            else if (context.canceled)
            {
                IsRunning = false;

                animator.SetBool("slide", false);
                slide = false;

                

            }
        }
        else
        {
            IsRunning = false;
            animator.SetBool("slide", false);
            slide = false;
        }
        
    }
    public void Onjump(InputAction.CallbackContext context)
    {
        if(context .started&&td.isGrounded&&CanMove&&!slide &&!crouch   )
        {
            animator.SetTrigger("jump");
            rb.velocity = new Vector2(rb.velocity.x, jumpImpuse*2);
        }
    }
    public float attackTime = 0;
    public bool closeAttck = false;
    public void OnAttack(InputAction.CallbackContext context)
    {
        if(animator .GetBool ("slide")==false   &&animator .GetBool ("crouch")==false )
        {
            if (context.started)
            {
                closeAttck = false;
                animator.SetTrigger("attack");
                animator.SetBool("IsAttack", true);
                if (td.isGrounded == false)
                {
                    if (rb.velocity.y > 0)
                    {
                        rb.gravityScale = 3f;
                    }
                    else
                    {
                        rb.gravityScale = 0.8f;
                    }

                }
            }
            if (context.canceled)
            {
                closeAttck = true;

            }
        }
       
    }
    public void OnHit(int damage,Vector2 knockback)
    {
        lockVelocity = true;
        rb.velocity = new Vector2(knockback.x, rb.velocity.y + knockback.y);
    }
    public void OnRangedAttack(InputAction.CallbackContext context)
    {
        if(!crouch &&!slide)
        {
            if (context.started)
            {
                animator.SetTrigger("rangedAttack");
            }
        }

    }
}
