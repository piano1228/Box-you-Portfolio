using UnityEngine;

public class Player : MonoBehaviour
{
    [SerializeField] private Rigidbody2D _rb;

    //スピード、ジャンプ力の指定
    [SerializeField] private float _moveSpeed;
    [SerializeField] public float jumpForce = 10.0f;

    //着地判定
    [SerializeField] private Transform groundChecker;
    [SerializeField] private float checkerRadius = 0.1f;
    [SerializeField] private LayerMask groundLayer;
    private bool isGrounded;

    //HighJump.csが着地判定を見るための変数
    public bool IsGrounded => isGrounded;

    //エフェクト再生用
    [SerializeField] private RectTransform playerRect;
    [SerializeField] private RectTransform jumpParticleRect;
    [SerializeField] private Vector2 particleOffset = new Vector2(0, -42);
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

    private void Walk()
    {
        float direction = Input.GetAxisRaw("Horizontal");

        _rb.linearVelocityX = direction * _moveSpeed;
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

        if ((Input.GetKeyDown(KeyCode.W)) && isGrounded == true)
        {
            AudioController.Instance.JampSE();

            // ジャンプエフェクトの位置を設定
            jumpParticleRect.position = playerRect.TransformPoint(particleOffset);

            // エフェクトを再生
            jumpParticle.Play();

            _rb.linearVelocityY = jumpForce;
        }
    }
}
