using UnityEngine;

// Source 風の移動。速度を読んで摩擦・加速を足し、書き戻すだけ。重力と面との衝突は PhysX に任せる
[RequireComponent(typeof(Rigidbody))]
public class SurfMovement : MonoBehaviour
{
    public float airAccelerate = 150f;    // 空中加速（sv_airaccelerate）
    public float airWishSpeed = 30f;      // 空中で目標とする速さの上限（strafe の肝）
    public float groundAccelerate = 5f;   // 地上加速（sv_accelerate）
    public float friction = 4f;           // 地上摩擦（sv_friction）
    public float stopSpeed = 100f;        // これ以下の速さでも摩擦はこの値で効く
    public float groundSpeed = 250f;      // 地上の最高速
    public float jumpSpeed = 301.993f;    // ジャンプの初速
    public float maxGroundAngle = 45f;    // これより急な面は接地扱いしない（サーフ面は滑る）

    public Vector2 moveInput;             // x=右, y=前（−1〜1）。PlayerInputReader が書く
    public bool jumpHeld;                 // 押しっぱなしで接地のたびに跳ぶ
    public Transform yawSource;           // wishdir のヨーを取る Transform（未設定なら自身）

    public bool IsGrounded { get; private set; }
    public Vector3 GroundNormal { get; private set; } = Vector3.up;
    public float HorizontalSpeed { get { var v = rb.linearVelocity; return new Vector2(v.x, v.z).magnitude; } }

    const float Radius = 16f, HalfHeight = 36f, GroundProbe = 2f;
    Rigidbody rb;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        if (yawSource == null) yawSource = transform;
    }

    // 補間 ON の Rigidbody は transform.position への書き込みを無視するので、生成直後に置いた位置をここで物理側へ移す
    void Start()
    {
        rb.position = transform.position;
    }

    public void Teleport(Vector3 position, float yaw)
    {
        rb.position = position;
        transform.position = position;
        rb.linearVelocity = Vector3.zero;
        yawSource.rotation = Quaternion.Euler(0f, yaw, 0f);
    }

    void FixedUpdate()
    {
        float dt = Time.fixedDeltaTime;

        // 接地判定: カプセル中心から下へ球を飛ばし、足元 + 2 以内の緩い面だけを地面とみなす
        IsGrounded = false;
        GroundNormal = Vector3.up;
        if (Physics.SphereCast(rb.position, Radius, Vector3.down, out var hit, HalfHeight - Radius + GroundProbe,
                               Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore)
            && Vector3.Angle(hit.normal, Vector3.up) <= maxGroundAngle
            && !hit.collider.name.StartsWith("Ramp"))   // Ramp は何度でも接地しない: 箱 2 枚の稜線にできる 30° の台に立てないように
        {
            IsGrounded = true;
            GroundNormal = hit.normal;
        }

        // wishdir: 入力をヨーだけで回した水平方向
        var wishdir = Quaternion.Euler(0f, yawSource.eulerAngles.y, 0f) * new Vector3(moveInput.x, 0f, moveInput.y);
        wishdir = wishdir.sqrMagnitude > 0f ? wishdir.normalized : Vector3.zero;

        var v = rb.linearVelocity;
        if (IsGrounded)
        {
            v = SurfMath.Friction(v, friction, stopSpeed, dt);
            v = SurfMath.Accelerate(v, wishdir, groundSpeed, groundAccelerate, dt);
            if (jumpHeld) v.y = jumpSpeed;
        }
        else
        {
            v = SurfMath.Accelerate(v, wishdir, Mathf.Min(groundSpeed, airWishSpeed), airAccelerate, dt);
        }
        rb.linearVelocity = v;
    }
}
