using UnityEngine;

public class Player : MonoBehaviour
{
    [SerializeField] private Rigidbody2D _rb;
    [SerializeField] private float _moveSpeed;

    [SerializeField] public float jumpForce = 10.0f;

    [SerializeField] private Transform groundChecker;

    [SerializeField] private float checkerRadius = 0.1f;
    //[SerializeField] private Vector2 checkerSize = new Vector2(1f, 0.5f);

    [SerializeField] private LayerMask groundLayer;

    private bool isGrounded;
    public bool IsGrounded => isGrounded;

    //エフェクト再生用
    [SerializeField] private RectTransform playerRect;
    [SerializeField] private RectTransform jumpParticleRect;
    [SerializeField] private Vector2 particleOffset = new Vector2(0, -40);
    [SerializeField] private ParticleSystem jumpParticle;


    private void Start()
    {
        _rb = GetComponent<Rigidbody2D>();
    }
    private void Update()
    {
        Walk();
        Jump();
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Walk()
    {
        float direction = Input.GetAxisRaw("Horizontal");

        _rb.linearVelocityX = direction * _moveSpeed;

       /* if (direction > 0)
        {
            sr.flipX = false;
        }
        else if (direction < 0)
        {
            sr.flipX = true;
        }*/
    }

    private void Jump()
    {

        if (Physics2D.OverlapCircle(groundChecker.position, checkerRadius, groundLayer))
        {
            isGrounded = true;
        }
        else
        {
            isGrounded = false;
        }

        if ((/*Input.GetKeyDown(KeyCode.Space) || */Input.GetKeyDown(KeyCode.W)) && isGrounded == true)
        {
            AudioController.Instance.JampSE();

            // ジャンプパーティクルの位置を設定
            jumpParticleRect.position = playerRect.TransformPoint(particleOffset);

            // パーティクルを再生
            jumpParticle.Play();

            _rb.linearVelocityY = jumpForce;
        }
    }

}
