using SymphonyFramework.FermataModule;
using UnityEngine;

/// <summary>
/// プレイヤーの HP。ダメージを受けたら少しの間無敵になって点滅し、0 になったら死亡を知らせる
/// ※岩などは当たったコライダーの GameObject から IPlayerDamageable を探すので、
///   トリガーではない Collider2D と同じ GameObject に付けること
/// </summary>
public class PlayerHealth : MonoBehaviour, IPlayerDamageable, IGameplayPausable
{
    [Header("HP")]
    [Tooltip("最大 HP")]
    [SerializeField] private int _maxHp = 3;
    [Tooltip("ダメージを受けたあとの無敵時間（秒）")]
    [SerializeField] private float _invincibleSeconds = 1.2f;

    [Header("見た目")]
    [Tooltip("無敵中に点滅させる体のスプライト")]
    [SerializeField] private SpriteRenderer _bodyRenderer;
    [Tooltip("点滅の速さ（1秒に何回切り替えるか）")]
    [SerializeField] private float _blinkRate = 10f;

    /// <summary>今の HP</summary>
    private int _currentHp;
    /// <summary>無敵の残り時間（秒。0 なら無敵ではない）</summary>
    private float _invincibleTimer = 0f;
    /// <summary>死亡済みか（死亡の通知を1回だけにする）</summary>
    private bool _isDead = false;
    /// <summary>ポーズ中か</summary>
    private bool _isPaused = false;

    /// <summary>今の HP</summary>
    public int CurrentHp => _currentHp;
    /// <summary>最大 HP</summary>
    public int MaxHp => _maxHp;
    /// <summary>無敵中か</summary>
    public bool IsInvincible => _invincibleTimer > 0f;
    /// <summary>死亡済みか</summary>
    public bool IsDead => _isDead;

    private void Awake()
    {
        _currentHp = _maxHp;
    }

    private void OnEnable()
    {
        Fermata.Register(this);
    }

    private void OnDisable()
    {
        Fermata.Unregister(this);
    }

    private void Start()
    {
        GameEvents.RaisePlayerHpChanged(_currentHp, _maxHp);
    }

    private void Update()
    {
        if (_isPaused || _invincibleTimer <= 0f) return;
        _invincibleTimer -= Time.deltaTime;
        if (_bodyRenderer == null) return;
        if (_invincibleTimer <= 0f)
        {
            // 無敵が終わったら必ず表示に戻す
            _bodyRenderer.enabled = true;
        }
        else
        {
            // 残り時間を使って表示 / 非表示を交互に切り替える
            _bodyRenderer.enabled = Mathf.FloorToInt(_invincibleTimer * _blinkRate) % 2 == 0;
        }
    }

    /// <summary>
    /// ダメージを受ける（無敵中・死亡済みなら何もしない）
    /// </summary>
    public void TakeDamage(int amount)
    {
        if (_isDead || _invincibleTimer > 0f || amount <= 0) return;
        _currentHp = Mathf.Max(0, _currentHp - amount);
        GameEvents.RaisePlayerHpChanged(_currentHp, _maxHp);
        if (_currentHp <= 0)
        {
            _isDead = true;
            GameEvents.RaisePlayerDead();
            return;
        }

        _invincibleTimer = _invincibleSeconds;
    }

    /// <summary>
    /// HP を回復する（最大 HP まで）。もう満タン・死亡済みなら何もせず false を返す
    /// </summary>
    public bool Heal(int amount)
    {
        if (_isDead || amount <= 0 || _currentHp >= _maxHp) return false;
        _currentHp = Mathf.Min(_currentHp + amount, _maxHp);
        GameEvents.RaisePlayerHpChanged(_currentHp, _maxHp);
        return true;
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
