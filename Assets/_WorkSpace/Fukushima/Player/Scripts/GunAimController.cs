using SymphonyFramework.FermataModule;
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// 銃（GunPivot）をマウスカーソルの方向へ回すクラス
/// ※角度は「右 = 0度・上 = 90度」。後ろを向かないよう決めた範囲に収める
/// </summary>
public class GunAimController : MonoBehaviour, IGameplayPausable
{
    [Header("入力")]
    [Tooltip("プレイヤーの入力（PlayerInputActions）。Player/Aim でマウスが動いたかを調べる")]
    [SerializeField] private InputActionAsset _inputActions;

    [Header("銃")]
    [Tooltip("回転させる銃の根元（持ち手側が回転の中心）")]
    [SerializeField] private Transform _gunPivot;
    [Tooltip("弾が出る銃口の位置")]
    [SerializeField] private Transform _muzzlePoint;
    [Tooltip("マウス位置をワールド座標に変えるカメラ（空ならメインカメラ）")]
    [SerializeField] private Camera _camera;

    [Header("角度の範囲（度）")]
    [Tooltip("一番下に向けられる角度")]
    [SerializeField] private float _minAngle = -35f;
    [Tooltip("一番上に向けられる角度")]
    [SerializeField] private float _maxAngle = 80f;

    private InputAction _aimAction;
    /// <summary>今の銃の角度（度）</summary>
    private float _aimAngle = 30f;
    /// <summary>SetAimAngle で角度を決めたか（マウスが動くまでその角度を保つ）</summary>
    private bool _isManualAim = false;
    /// <summary>ポーズ中か</summary>
    private bool _isPaused = false;

    /// <summary>今の銃の角度（度）</summary>
    public float AimAngle => _aimAngle;
    /// <summary>弾を飛ばす向き（長さ1）</summary>
    public Vector2 AimDirection => _gunPivot != null ? (Vector2)_gunPivot.right : Vector2.right;
    /// <summary>弾が出る銃口</summary>
    public Transform MuzzlePoint => _muzzlePoint;

    private void Awake()
    {
        if (_inputActions != null)
        {
            _aimAction = _inputActions.FindAction("Player/Aim");
        }

        ApplyAngle();
    }

    private void OnEnable()
    {
        if (_aimAction != null) _aimAction.Enable();
        Fermata.Register(this);
    }

    private void OnDisable()
    {
        if (_aimAction != null) _aimAction.Disable();
        Fermata.Unregister(this);
    }

    private void Update()
    {
        if (_isPaused) return;
        // マウスが動いたら、手動で決めた角度をやめてマウスに合わせる
        if (_aimAction != null && _aimAction.ReadValue<Vector2>() != Vector2.zero)
        {
            _isManualAim = false;
        }

        if (!_isManualAim)
        {
            AimAtMouse();
        }
    }

    /// <summary>
    /// 銃の角度を直接決める（テスト用。マウスが動くまでこの角度のまま）
    /// </summary>
    public void SetAimAngle(float angleDeg)
    {
        _isManualAim = true;
        _aimAngle = Mathf.Clamp(angleDeg, _minAngle, _maxAngle);
        ApplyAngle();
    }

    public void Pause()
    {
        _isPaused = true;
    }

    public void Resume()
    {
        _isPaused = false;
    }

    /// <summary>
    /// 画面上のマウスの位置をワールド座標に変えて、銃の根元からその方向へ向ける
    /// </summary>
    private void AimAtMouse()
    {
        Camera cam = _camera != null ? _camera : Camera.main;
        if (cam == null || Mouse.current == null || _gunPivot == null) return;
        Vector3 mouseScreen = Mouse.current.position.ReadValue();
        Vector3 mouseWorld = cam.ScreenToWorldPoint(mouseScreen);
        Vector2 toMouse = (Vector2)(mouseWorld - _gunPivot.position);
        if (toMouse.sqrMagnitude < 0.0001f) return;    // ほぼ同じ位置なら向きが決まらないので何もしない
        // Atan2 で「右から何度か」を求める
        float angle = Mathf.Atan2(toMouse.y, toMouse.x) * Mathf.Rad2Deg;
        _aimAngle = Mathf.Clamp(angle, _minAngle, _maxAngle);
        ApplyAngle();
    }

    /// <summary>
    /// 今の角度を銃の根元の回転に反映する
    /// </summary>
    private void ApplyAngle()
    {
        if (_gunPivot != null)
        {
            _gunPivot.localRotation = Quaternion.Euler(0f, 0f, _aimAngle);
        }
    }
}
