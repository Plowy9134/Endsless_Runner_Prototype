using UnityEngine;
using System.Collections;
using System;
public class PlayerController : MonoBehaviour
{
    public enum PlayerState
    {
        Idle,
        Running,
        Jumping,
        Dead
    }
    public PlayerState currentState;
    [Header("Movement")]
    [SerializeField] private float jumpForce = 7f;
    [SerializeField] private Transform groundCheck;
    [SerializeField] private LayerMask groundLayer;
    private Rigidbody2D rb;
    private Animator animator;
    private CapsuleCollider2D playerCollider;
    private SpriteRenderer playerSprite;
    private bool isGrounded;
    private bool isStarted;
    [Header("Others")]
    [SerializeField] private GameObject EndUI;
    [SerializeField] private Color deathPlayerColor;
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        playerCollider = GetComponent<CapsuleCollider2D>();
        playerSprite = GetComponent<SpriteRenderer>();
        currentState = PlayerState.Idle;
    }
    void Update()
    {
        if (!isStarted) return;
        CheckGround();
        HandleInput();
        UpdateState();
        UpdateAnimation();
    }
    IEnumerator StartPlayer()
    {
        yield return new WaitForSeconds(2f);
        isStarted = true;
        currentState = PlayerState.Running;
    }
    void HandleInput()
    {
        if (Input.GetKey(KeyCode.Space) && isGrounded)
        {
            Jump();
        }
    }
    void Jump()
    {
        rb.velocity = new Vector2(rb.velocity.x, jumpForce);
        currentState = PlayerState.Jumping;
    }
    void CheckGround()
    {
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, 0.1f, groundLayer);
        if (isGrounded && currentState == PlayerState.Jumping)
        {
            currentState = PlayerState.Running;
        }
    }
    void UpdateState()
    {
        if (!isGrounded)
        {
            currentState = PlayerState.Jumping;
        }
    }
    void UpdateAnimation()
    {
        switch (currentState)
        {
            case PlayerState.Running:
                animator.SetBool("Run", true);
                animator.SetBool("Jump", false);
                break;
            case PlayerState.Jumping:
                animator.SetBool("Jump", true);
                break;
            case PlayerState.Dead:
                animator.SetBool("Death", true);
                break;
        }
    }
    private void OnEnable()
    {
        MenuButtons.StartGame += PlayerController_StartPlayer;
        PlayerInteractive.DeathPlayer += PlayerController_DeathPlayer;
    }
    private void PlayerController_StartPlayer()
    {
        StartCoroutine(StartPlayer());
    }
    private void PlayerController_DeathPlayer()
    {
        rb.velocity = new Vector2(rb.velocity.x, jumpForce);
        rb.velocity = new Vector2(rb.velocity.x, jumpForce);
        currentState = PlayerState.Dead;
        playerCollider.isTrigger = true;
        playerSprite.color = deathPlayerColor;
        StartCoroutine(GameEnd());
    }
    IEnumerator GameEnd()
    {
        yield return new WaitForSeconds(2f);
        EndUI.SetActive(true);
        Time.timeScale = 0f;
    }
    private void OnDisable()
    {
        MenuButtons.StartGame -= PlayerController_StartPlayer;
        PlayerInteractive.DeathPlayer -= PlayerController_DeathPlayer;
    }
}