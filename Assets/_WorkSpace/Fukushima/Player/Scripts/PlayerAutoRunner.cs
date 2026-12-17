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
    [Tooltip("右へ走る速さ")]
    [SerializeField] private float _runSpeed = 5f;
    [Tooltip("ジャンプした瞬間の上向きの速さ")]
    [SerializeField] private float _jumpVelocity = 12f;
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

    private Rigidbody2D _rb;
    private InputAction _jumpAction;
    /// <summary>ゲーム開始時の位置（次の周が始まったらここへ戻る）</summary>
    private Vector3 _startPosition;
    /// <summary>床の上にいるか</summary>
    private bool _isGrounded = false;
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
        // 横は一定の速さで右へ。縦は重力・ジャンプに任せる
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
        _rb.linearVelocity = new Vector2(_rb.linearVelocity.x, _jumpVelocity);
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
        _savedVelocity = Vector2.zero;  // ポーズ中に戻されたとき、再開で前の速度が戻らないように
    }
}
