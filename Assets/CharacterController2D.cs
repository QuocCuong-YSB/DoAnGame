using UnityEngine;
using System.Collections;

public class CharacterController2D : MonoBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] private float m_JumpForce = 400f;
    [Range(0, .3f)] [SerializeField] private float m_MovementSmoothing = .05f;
    [SerializeField] private bool m_AirControl = false;

    [Header("Ability: Double Jump")]
    [SerializeField] private int m_DefaultExtraJumps = 1;
    private int m_ExtraJumps;

    [Header("Ability: Dash")]
    [SerializeField] private float m_DashForce = 20f;
    [SerializeField] private float m_DashTime = 0.2f;
    [SerializeField] private float m_DashCooldown = 1f;
    private bool m_IsDashing;
    private bool m_CanDash = true;

    [Header("Detection")]
    [SerializeField] private LayerMask m_WhatIsGround;
    [SerializeField] private Transform m_GroundCheck;
    const float k_GroundedRadius = .2f;
    private bool m_Grounded;

    private Rigidbody2D m_Rigidbody2D;
    private bool m_FacingRight = true;
    private Vector3 m_Velocity = Vector3.zero;
    private Collider2D[] m_GroundColliders = new Collider2D[10];

    private void Awake()
    {
        m_Rigidbody2D = GetComponent<Rigidbody2D>();
        m_ExtraJumps = m_DefaultExtraJumps;
    }

    private void FixedUpdate()
    {
        m_Grounded = false;
        int count = Physics2D.OverlapCircleNonAlloc(m_GroundCheck.position, k_GroundedRadius, m_GroundColliders, m_WhatIsGround);
        for (int i = 0; i < count; i++)
        {
            if (m_GroundColliders[i].gameObject != gameObject)
            {
                m_Grounded = true;
                if (!m_IsDashing) m_ExtraJumps = m_DefaultExtraJumps;
            }
        }
    }

    public void Move(float move, bool crouch, bool jump)
    {
        // Nếu đang lướt thì không nhận thêm input di chuyển
        if (m_IsDashing) return;

        // Kích hoạt Dash bằng nút Crouch cũ
        if (crouch && m_CanDash)
        {
            StartCoroutine(DashAction());
            return;
        }

        if (m_Grounded || m_AirControl)
        {
            // Tính toán vận tốc (Đã sửa lỗi trùng tên biến targetVelocity)
            Vector3 v_Target = new Vector2(move * 10f, m_Rigidbody2D.velocity.y);
            m_Rigidbody2D.velocity = Vector3.SmoothDamp(m_Rigidbody2D.velocity, v_Target, ref m_Velocity, m_MovementSmoothing);

            if (move > 0 && !m_FacingRight) Flip();
            else if (move < 0 && m_FacingRight) Flip();
        }

        if (jump)
        {
            if (m_Grounded)
            {
                ExecuteJump();
            }
            else if (m_ExtraJumps > 0)
            {
                m_ExtraJumps--;
                ExecuteJump();
            }
        }
    }

    private void ExecuteJump()
    {
        m_Grounded = false;
        m_Rigidbody2D.velocity = new Vector2(m_Rigidbody2D.velocity.x, 0);
        m_Rigidbody2D.AddForce(new Vector2(0f, m_JumpForce));
    }

    private IEnumerator DashAction()
    {
        m_CanDash = false;
        m_IsDashing = true;

        float originalGravity = m_Rigidbody2D.gravityScale;
        m_Rigidbody2D.gravityScale = 0f; // Không bị rơi khi đang lướt

        float dashDir = m_FacingRight ? 1f : -1f;
        m_Rigidbody2D.velocity = new Vector2(dashDir * m_DashForce, 0f);

        yield return new WaitForSeconds(m_DashTime);

        m_Rigidbody2D.gravityScale = originalGravity;
        m_IsDashing = false;

        yield return new WaitForSeconds(m_DashCooldown);
        m_CanDash = true;
    }

    private void Flip()
    {
        m_FacingRight = !m_FacingRight;
        Vector3 theScale = transform.localScale;
        theScale.x *= -1;
        transform.localScale = theScale;
    }
}