using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [SerializeField] float speed = 10f;
    [SerializeField] float jumpForce = 5f;
    [SerializeField] Transform groundCheck;
    [SerializeField] float checkRadious = 0.2f;
    [SerializeField] LayerMask groundLayer;

    Animator anim;
    Rigidbody2D rb;
    float horizontalInput;
    

    SpriteRenderer rbsprite;

    bool isGrounded = true;
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rbsprite = GetComponent<SpriteRenderer>();
        anim = GetComponent<Animator>();

        isGrounded = Physics2D.OverlapCircle(groundCheck.position, checkRadious, groundLayer);
    }

    // Update is called once per frame
    void Update()
    {
        horizontalInput = Input.GetAxisRaw("Horizontal");

        if (horizontalInput > 0){rbsprite.flipX = false;}
        else if (horizontalInput < 0) { rbsprite.flipX = true; ;}

        if (Input.GetButtonDown("Jump") && isGrounded)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
            
        }

        anim.SetFloat("speed", Mathf.Abs(horizontalInput));
        anim.SetBool("isJumping", !isGrounded);


    }

    void FixedUpdate()
    {
        rb.linearVelocity = new Vector2(horizontalInput * speed, rb.linearVelocity.y);

        isGrounded = Physics2D.OverlapCircle(groundCheck.position, checkRadious, groundLayer);
    }



}
