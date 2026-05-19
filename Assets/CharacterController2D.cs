using System.Collections;
using UnityEngine;
using UnityEngine.Events;

public class CharacterController2D : MonoBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] private float m_JumpForce = 400f;
    [Range(0, .3f)][SerializeField] private float m_MovementSmoothing = .05f;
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

    [Header("Events")]
    [Space]
    public UnityEvent OnLandEvent;

    [System.Serializable]
    public class BoolEvent : UnityEvent<bool> { }
    public BoolEvent OnCrouchEvent;

    private void Awake()
    {
        m_Rigidbody2D = GetComponent<Rigidbody2D>();
        m_ExtraJumps = m_DefaultExtraJumps;

        if (OnLandEvent == null) OnLandEvent = new UnityEvent();
    }

    private void FixedUpdate()
    {
        bool wasGrounded = m_Grounded;
        m_Grounded = false;

        // Kiểm tra xem bán kính check ground có chạm vào Layer Ground không
        int count = Physics2D.OverlapCircleNonAlloc(m_GroundCheck.position, k_GroundedRadius, m_GroundColliders, m_WhatIsGround);
        for (int i = 0; i < count; i++)
        {
            if (m_GroundColliders[i].gameObject != gameObject)
            {
                m_Grounded = true;

                // Nếu lượt trước ĐANG TRÊN KHÔNG (wasGrounded == false) mà lượt này CHẠM ĐẤT
                if (!wasGrounded)
                {
                    OnLandEvent.Invoke(); // KÍCH HOẠT EVENT TIẾP ĐẤT Ở ĐÂY!
                    if (!m_IsDashing) m_ExtraJumps = m_DefaultExtraJumps; // Reset lại số lần nhảy phụ
                }
            }
        }
    }

    public void Move(float move, bool crouch, bool jump)
    {
        if (m_IsDashing) return;

        // Kích hoạt Dash bằng nút Crouch cũ
        if (crouch && m_CanDash)
        {
            StartCoroutine(DashAction());
            return;
        }

        if (m_Grounded || m_AirControl)
        {
            Vector3 v_Target = new Vector2(move * 10f, m_Rigidbody2D.linearVelocity.y);
            m_Rigidbody2D.linearVelocity = Vector3.SmoothDamp(m_Rigidbody2D.linearVelocity, v_Target, ref m_Velocity, m_MovementSmoothing);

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
        m_Rigidbody2D.linearVelocity = new Vector2(m_Rigidbody2D.linearVelocity.x, 0);
        m_Rigidbody2D.AddForce(new Vector2(0f, m_JumpForce));
    }

    private IEnumerator DashAction()
    {
        m_CanDash = false;
        m_IsDashing = true;

        float originalGravity = m_Rigidbody2D.gravityScale;
        m_Rigidbody2D.gravityScale = 0f;

        float dashDir = m_FacingRight ? 1f : -1f;
        m_Rigidbody2D.linearVelocity = new Vector2(dashDir * m_DashForce, 0f);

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