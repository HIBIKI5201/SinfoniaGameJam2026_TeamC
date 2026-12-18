using SymphonyFramework.FermataModule;
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// 左クリック（長押しで連射）で、銃口から放物線を描く弾を撃つクラス
/// ※銃の向き（GunAimController の Update）が決まったあとに撃つため、少し後に実行する
/// </summary>
[DefaultExecutionOrder(10)]
public class ParabolicShooter : MonoBehaviour, IGameplayPausable
{
    [Header("入力")]
    [Tooltip("プレイヤーの入力（PlayerInputActions）。Player/Fire を使う")]
    [SerializeField] private InputActionAsset _inputActions;

    [Header("参照")]
    [Tooltip("残弾を管理する AmmoController")]
    [SerializeField] private AmmoController _ammoController;
    [Tooltip("銃の向きと銃口を持つ GunAimController")]
    [SerializeField] private GunAimController _gunAim;
    [Tooltip("撃つ弾の Prefab（Bullet）")]
    [SerializeField] private Bullet _bulletPrefab;

    [Header("弾の飛び方（予測ガイドもこの値を使う）")]
    [Tooltip("弾の初速（速いほど遠くへ飛ぶ）")]
    [SerializeField] private float _launchSpeed = 12f;
    [Tooltip("弾にかかる重力の倍率（1 = ふつうの重力）")]
    [SerializeField] private float _bulletGravityScale = 1f;

    [Header("弾の色（並び順は Seed / Water / Fertilizer）")]
    [Tooltip("弾種ごとの色（HUD の色と同じにする）")]
    [SerializeField] private Color[] _ammoColors = { new Color(1f, 0.85f, 0.2f), new Color(0.2f, 0.6f, 1f), new Color(0.65f, 0.8f, 0.2f) };

    private InputAction _fireAction;
    /// <summary>撃った音を鳴らす GameAudioController（シーンから自動で探す）</summary>
    private GameAudioController _audio;
    /// <summary>ポーズ中か</summary>
    private bool _isPaused = false;

    /// <summary>弾の初速</summary>
    public float LaunchSpeed => _launchSpeed;
    /// <summary>弾にかかる重力の倍率</summary>
    public float BulletGravityScale => _bulletGravityScale;

    private void Awake()
    {
        if (_inputActions != null)
        {
            _fireAction = _inputActions.FindAction("Player/Fire");
        }
    }

    private void OnEnable()
    {
        if (_fireAction != null) _fireAction.Enable();
        Fermata.Register(this);
    }

    private void OnDisable()
    {
        if (_fireAction != null) _fireAction.Disable();
        Fermata.Unregister(this);
    }

    private void Update()
    {
        if (_isPaused || _fireAction == null) return;
        // 押している間は撃ち続ける（間隔は AmmoController の待ち時間で決まる）
        if (_fireAction.IsPressed())
        {
            TryShoot();
        }
    }

    /// <summary>
    /// 弾が残っていれば1発撃つ（撃てたら true）
    /// </summary>
    public bool TryShoot()
    {
        if (_isPaused || _ammoController == null || _gunAim == null || _bulletPrefab == null) return false;
        if (!_ammoController.TryConsumeForShot(out AmmoType ammoType)) return false;
        Transform muzzle = _gunAim.MuzzlePoint;
        Bullet bullet = Instantiate(_bulletPrefab, muzzle.position, Quaternion.identity);
        Vector2 velocity = _gunAim.AimDirection * _launchSpeed;
        bullet.Launch(ammoType, velocity, GetAmmoColor(ammoType), _bulletGravityScale);
        PlayShotSound(ammoType);
        return true;
    }

    /// <summary>
    /// 撃った音を鳴らす（GameAudioController が見つからなければ鳴らさない）
    /// </summary>
    private void PlayShotSound(AmmoType ammoType)
    {
        if (_audio == null)
        {
            _audio = FindFirstObjectByType<GameAudioController>();
        }

        if (_audio != null)
        {
            _audio.PlayShot(ammoType);
        }
    }

    /// <summary>
    /// 弾種の色を返す（色が足りないときは白）
    /// </summary>
    public Color GetAmmoColor(AmmoType ammoType)
    {
        int index = (int)ammoType;
        if (index < _ammoColors.Length)
        {
            return _ammoColors[index];
        }

        return Color.white;
    }

    public void Pause()
    {
        _isPaused = true;
    }

    public void Resume()
    {
        _isPaused = false;
    }
}
