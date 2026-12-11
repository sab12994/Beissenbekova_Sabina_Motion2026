using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    public Rigidbody2D rb;
    public float maxSpeed = 0.5f;
    public float accelerationTIme = 0.1f;
    float acceleration;

    public SpriteRenderer player;
    public LayerMask layerMask;

    public float friction;

    float gravity;
    public float apexHeight = 4f;
    float higherApexHeight = 7f;
    public float apexTIme = 4f;
    float initialJumpVelocity;
    bool wasJumpTriggered = false;

    public float terminalSpeed;

    //public float coyoteTime;
    public float highJumpTimer;
    public float timeAfterDashing;


    public GameObject bombPrefab;
    public float spawningTime;
    public Transform spawningPos1;
    public Transform spawningPos2;


    public enum MoveState
    {
        idle, move, walk, jump
    }
    private MoveState currentMoveState = MoveState.idle;

    private bool isDashing = false;
    public float dashSpeed;
    private bool dashTriggered;

    public float timeDashing;
    public float dashDuration;

    public enum FacingDirection
    {
        left, right
    }

    // Start is called before the first frame update
    void Start()
    {
        acceleration = maxSpeed / accelerationTIme;


        gravity = -2f * apexHeight / (apexTIme * apexTIme);
        initialJumpVelocity = 2f * apexHeight / apexTIme;

    }

    // Update is called once per frame
    void FixedUpdate()
    {
        
        //The input from the player needs to be determined and then passed in the to the MovementUpdate which should
        //manage the actual movement of the character.
        Vector2 playerInput = new Vector2();
        

        if (Keyboard.current.aKey.isPressed)
        {
            playerInput.x -= 1f;
            //player.flipX = false;


        }
        if (Keyboard.current.dKey.isPressed)
        {
            playerInput.x += 1f;
        }


        MovementUpdate(playerInput);
     

    }

    void Update()
    {
        //spawningTime += Time.deltaTime;

        //if (spawningTime > 0.8f)
        //{
        //    spawningTime = 0f;
        //    bombSpawn();
        //}


        if (Keyboard.current.leftShiftKey.wasPressedThisFrame)
        {
            isDashing = true; //doesn't work, try solve it later
            dashTriggered = true;
        }
                       

        if (Keyboard.current.spaceKey.wasPressedThisFrame && IsGrounded() == true)
        {
            wasJumpTriggered = true;

            highJumpTimer += 1f; //timer for the higherApexHeight duration

            //coyoteTime = 0f; //sets the timer to 0 to start counting up again

        }

        if (Keyboard.current.ctrlKey.wasPressedThisFrame)
        {
           
                if(Keyboard.current.spaceKey.isPressed == true)
                {
                    if (highJumpTimer >= 1f)
                    {
                        apexHeight = higherApexHeight; //setting the new max jump height 
                        wasJumpTriggered = true;
                        highJumpTimer = 0f; //setting the timer back to 0
                    }
                }               
            
            //coyoteTime = 0f; //sets the timer to 0 to start counting up again

        }
        else
        {            
            apexHeight = 4f;
        }


    }

    void bombSpawn()
    {
        float spawnLocX = Random.Range(spawningPos1.position.x, spawningPos2.position.x);
        float spawnLocY = Random.Range(spawningPos1.position.y, spawningPos2.position.y);
        Vector2 spawnLoc = new Vector3(spawnLocX, spawnLocY, -1f);

        GameObject clone = Instantiate(bombPrefab, spawnLoc, Quaternion.identity);
    }

    private void MovementUpdate(Vector2 playerInput)
    {     

        Vector2 newVelocity = rb.linearVelocity;
        newVelocity = WalkUpdate(playerInput, newVelocity);


        
        if (!isDashing)
        {
            newVelocity = WalkUpdate(playerInput, newVelocity);
            
        } 
        else
        {
            if (dashTriggered)
            {
                if (player.flipX == true)
                {
                    newVelocity.x = -dashSpeed;
                }
                else
                {
                    newVelocity.x = dashSpeed;
                }

                dashTriggered = false;
            }

            timeDashing += Time.deltaTime;

            if (timeDashing > dashDuration)
            {
                isDashing = false;
                timeDashing = 0f;

                timeAfterDashing += Time.deltaTime;
                maxSpeed = 4f;
            }

            if (timeAfterDashing > 3f)
            {
                maxSpeed = 0.5f;
            }

        }
        

        rb.linearVelocity = newVelocity;
        print("rb velocity: " + rb.linearVelocity);

    }

    private Vector2 WalkUpdate(Vector2 playerInput, Vector2 newVelocity)
    {
        newVelocity.y += gravity * Time.deltaTime;
              

        if (playerInput.x != 0f)
        {
            print("accelerating: " + (playerInput * acceleration * Time.deltaTime));
            //accelerate
            newVelocity += playerInput * acceleration * Time.deltaTime;

        }
        else
        {
            //something

        }

        if (newVelocity.y < -terminalSpeed) // if new velocity is negative it means the player is falling down
        {
            newVelocity.y = -terminalSpeed; // sets the deceleration speed to be the same
        }

        if (wasJumpTriggered)
        {
            newVelocity.y = initialJumpVelocity;

            wasJumpTriggered = false;
        }

        print("returning newVelocity: " + newVelocity);
        return newVelocity;
    }

    public bool IsWalking()
    {        
        if (rb.linearVelocity.x < - 0.01f)
        {
            return true;
        }
        if (rb.linearVelocity.x > 0.01f)
        {
            return true;
        }
        return false;
    }

    public bool IsGrounded()
    {
        if (Physics2D.Raycast(player.transform.position, -player.transform.up, 1f, layerMask))
        {            
            return true;            
        }
        else
        {            
            //if (coyoteTime <= 1f) //timer for the double jumping 
            //{
            //    coyoteTime += Time.deltaTime;
            //    return true;
            //}
            return false;
        }  
    }

    public FacingDirection GetFacingDirection()
    {
        if (rb.linearVelocity.x < - 0.01f)
        {
            return FacingDirection.left;
        } 
        if (rb.linearVelocity.x > 0.01f)
        {
            return FacingDirection.right;
        }

        if (player.flipX == true)
        {
            return FacingDirection.left;
        } 
        else
        {
            return FacingDirection.right;
        }        

    }
}
