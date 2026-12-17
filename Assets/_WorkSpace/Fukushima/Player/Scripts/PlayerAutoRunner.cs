using SymphonyFramework.FermataModule;
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// プレイヤーを右へ自動で走らせ、ジャンプ（長押しで高く・早く離すと低く）させるクラス
/// ※同じ GameObject に Rigidbody2D（Dynamic）と、トリガーではない Collider2D を付けること
/// </summary>
[RequireComponent(typeof(Rigidbody2D))]
public class PlayerAutoRunner : MonoBehaviour, IGameplayPausable
{
    [Header("入力")]
    [Tooltip("プレイヤーの入力（PlayerInputActions）。Player/Jump を使う")]
    [SerializeField] private InputActionAsset _inputActions;

    [Header("走る・跳ぶ")]
    [Tooltip("右へ走る速さ（アニメーションに合わせるため 2 より小さくしない）")]
    [SerializeField, Min(MinRunSpeed)] private float _runSpeed = 5f;
    [Tooltip("ジャンプの高さ（足元から何マス上まで跳ぶか）")]
    [SerializeField, Min(0.5f)] private float _jumpHeight = 2.5f;
    [Tooltip("1回のジャンプで前へ進む距離（マス）。長くするほど角度がなだらかになり、ふわっと長く跳ぶ。横の速さは走る速さのまま変わらない")]
    [SerializeField, Min(1f)] private float _jumpDistance = 4.5f;
    [Tooltip("上昇中にジャンプボタンを離したとき、上向きの速さに掛ける値（小さいほど低いジャンプ）")]
    [SerializeField] private float _jumpCutMultiplier = 0.5f;

    [Header("接地判定")]
    [Tooltip("足元の位置（この点のまわりに床があれば接地）")]
    [SerializeField] private Transform _groundCheck;
    [Tooltip("足元を調べる円の半径")]
    [SerializeField] private float _groundCheckRadius = 0.1f;

    [Header("見た目")]
    [Tooltip("体のアニメーター（IsGrounded を渡す）")]
    [SerializeField] private Animator _bodyAnimator;

    /// <summary>走る速さの下限（これより遅いと走りのアニメーションと合わない）</summary>
    private const float MinRunSpeed = 2f;

    private Rigidbody2D _rb;
    private InputAction _jumpAction;
    /// <summary>ゲーム開始時の位置（次の周が始まったらここへ戻る）</summary>
    private Vector3 _startPosition;
    /// <summary>床の上にいるか</summary>
    private bool _isGrounded = false;
    /// <summary>地上での重力の倍率（Rigidbody2D の Gravity Scale。着地したらこれに戻す）</summary>
    private float _groundGravityScale;
    /// <summary>ポーズ中か</summary>
    private bool _isPaused = false;
    /// <summary>ポーズ直前の速度（再開したときに戻す）</summary>
    private Vector2 _savedVelocity;

    /// <summary>床の上にいるか</summary>
    public bool IsGrounded => _isGrounded;

    private void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
        _rb.freezeRotation = true;
        _startPosition = transform.position;
        // Inspector で 2 より小さい値が入っていても、2 で走らせる
        _runSpeed = Mathf.Max(_runSpeed, MinRunSpeed);
        _groundGravityScale = _rb.gravityScale;
        if (_inputActions != null)
        {
            _jumpAction = _inputActions.FindAction("Player/Jump");
        }
    }

    private void OnEnable()
    {
        if (_jumpAction != null) _jumpAction.Enable();
        GameEvents.OnLapChanged += HandleLapChanged;
        Fermata.Register(this);
    }

    private void OnDisable()
    {
        if (_jumpAction != null) _jumpAction.Disable();
        GameEvents.OnLapChanged -= HandleLapChanged;
        Fermata.Unregister(this);
    }

    private void Update()
    {
        if (_isPaused || _jumpAction == null) return;
        // ボタンを押した瞬間：床の上ならジャンプ
        if (_jumpAction.WasPressedThisFrame())
        {
            Jump();
        }

        // ボタンを離した瞬間：まだ上昇中ならジャンプを低くする
        if (_jumpAction.WasReleasedThisFrame())
        {
            ReleaseJump();
        }
    }

    private void FixedUpdate()
    {
        if (_isPaused) return;
        _isGrounded = CheckGrounded();
        // 床の上にいて上に動いていなければ（＝着地している）、重力を地上の強さに戻す
        // ※跳んだ直後は足がまだ床に触れているが、上向きに動いているので戻さない
        if (_isGrounded && _rb.linearVelocity.y <= 0f)
        {
            _rb.gravityScale = _groundGravityScale;
        }

        // 横はいつも走る速さで右へ（ジャンプ中も同じ）。縦は重力・ジャンプに任せる
        _rb.linearVelocity = new Vector2(_runSpeed, _rb.linearVelocity.y);
        if (_bodyAnimator != null)
        {
            _bodyAnimator.SetBool("IsGrounded", _isGrounded);
        }
    }

    /// <summary>
    /// 床の上にいればジャンプする（テストからも呼べる）
    /// </summary>
    public void Jump()
    {
        if (_isPaused || !_isGrounded) return;

        // 横の速さは走る速さのままなので、「前へ進む距離 ÷ 走る速さ」が空中にいる時間になる
        float airTime = _jumpDistance / _runSpeed;
        // その時間でちょうど「高さ」まで上がって降りてくる、上向きの速さと重力を求める
        //   上向きの速さ = 4 × 高さ ÷ 空中にいる時間
        //   重力の強さ   = 8 × 高さ ÷ (空中にいる時間 × 空中にいる時間)
        float jumpSpeedY = 4f * _jumpHeight / airTime;
        float gravity = 8f * _jumpHeight / (airTime * airTime);

        // 空中の間だけ重力の倍率を変える（着地したら FixedUpdate で元に戻す）
        _rb.gravityScale = gravity / Mathf.Abs(Physics2D.gravity.y);
        _rb.linearVelocity = new Vector2(_runSpeed, jumpSpeedY);
        _isGrounded = false;
    }

    /// <summary>
    /// ジャンプボタンを離したときの処理（上昇中なら上向きの速さを減らす）
    /// </summary>
    public void ReleaseJump()
    {
        if (_isPaused) return;
        if (_rb.linearVelocity.y > 0f)
        {
            _rb.linearVelocity = new Vector2(_rb.linearVelocity.x, _rb.linearVelocity.y * _jumpCutMultiplier);
        }
    }

    public void Pause()
    {
        _isPaused = true;
        _savedVelocity = _rb.linearVelocity;
        _rb.simulated = false;
        if (_bodyAnimator != null) _bodyAnimator.speed = 0f;
    }

    public void Resume()
    {
        if (!_isPaused) return;     // 止まっていないのに呼ばれたときは何もしない
        _isPaused = false;
        _rb.simulated = true;
        _rb.linearVelocity = _savedVelocity;
        if (_bodyAnimator != null) _bodyAnimator.speed = 1f;
    }

    /// <summary>
    /// 足元に「トリガーではない、自分以外のコライダー」（＝床）があるか調べる
    /// ※岩・害獣・畑・ゴールはトリガーなので床とみなさない
    /// </summary>
    private bool CheckGrounded()
    {
        if (_groundCheck == null) return false;
        Collider2D[] hits = Physics2D.OverlapCircleAll(_groundCheck.position, _groundCheckRadius);
        foreach (Collider2D hit in hits)
        {
            if (!hit.isTrigger && hit.attachedRigidbody != _rb)
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>
    /// 2周目以降が始まったら、スタート位置へ戻して止める
    /// </summary>
    private void HandleLapChanged(int currentLap, int maxLap)
    {
        if (currentLap <= 1) return;
        transform.position = _startPosition;
        _rb.position = _startPosition;
        _rb.linearVelocity = Vector2.zero;
        _rb.gravityScale = _groundGravityScale;   // ジャンプ中に戻されても、重力を地上の強さにする
        _savedVelocity = Vector2.zero;  // ポーズ中に戻されたとき、再開で前の速度が戻らないように
    }
}
