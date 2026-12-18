using SymphonyFramework.FermataModule;
using UnityEngine;

/// <summary>
/// 放物線を描いて飛ぶ弾。畑・害獣（IBulletTarget）に当たったら効果を与えて消える
/// ※Rigidbody2D（Dynamic・重力あり）と CircleCollider2D（Is Trigger = ON）を付けること
/// </summary>
[RequireComponent(typeof(Rigidbody2D))]
public class Bullet : MonoBehaviour, IGameplayPausable
{
    [Tooltip("当たらなかったときに自動で消えるまでの時間（秒）")]
    [SerializeField] private float _lifeTime = 5f;
    [Tooltip("畑・害獣・床に当たったときに出す演出（空なら何も出さない。弾の色に塗る）")]
    [SerializeField] private GameObject _hitEffectPrefab;
    [Tooltip("害獣を倒したときにもらえる肥料の弾の数")]
    [SerializeField] private int _pestRewardFertilizer = 1;
    [Tooltip("害獣を倒したときに出す「肥料 +1」の文字の色")]
    [SerializeField] private Color _pestRewardColor = new Color(0.42f, 0.77f, 0.23f);

    private Rigidbody2D _rb;
    private SpriteRenderer _spriteRenderer;
    /// <summary>この弾の種類</summary>
    private AmmoType _ammoType;
    /// <summary>もう何かに当たったか（2マス同時ヒット防止）</summary>
    private bool _hasHit = false;
    /// <summary>発射してからの飛行時間（秒。ポーズ中は進まない）</summary>
    private float _flightTime = 0f;
    /// <summary>ポーズ中か</summary>
    private bool _isPaused = false;
    /// <summary>ポーズ直前の速度（再開したときに戻す）</summary>
    private Vector2 _savedVelocity;

    /// <summary>この弾の種類</summary>
    public AmmoType AmmoType => _ammoType;
    /// <summary>発射してからの飛行時間（秒）</summary>
    public float FlightTime => _flightTime;

    private void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
        _spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void OnEnable()
    {
        Fermata.Register(this);
    }

    private void OnDisable()
    {
        Fermata.Unregister(this);
    }

    private void FixedUpdate()
    {
        if (_isPaused) return;
        // 物理の1ステップごとに飛行時間を数える（重力による動きと同じ刻みで数えるため）
        _flightTime += Time.fixedDeltaTime;
        if (_flightTime >= _lifeTime)
        {
            Destroy(gameObject);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (_hasHit) return;
        // 育ち切った作物は弾では収穫しないので、すり抜けて奥（上）の害獣に当たれるようにする
        if (other.TryGetComponent<FarmPlot>(out FarmPlot plot) && plot.PlotState == PlotState.Grown) return;
        // 畑・害獣など、弾が当たる対象なら効果を与えて消える
        if (other.TryGetComponent<IBulletTarget>(out IBulletTarget target))
        {
            _hasHit = true;
            // 害獣かどうかは、当てる前に調べておく（当てると害獣は消えてしまうため）
            bool isPest = other.GetComponent<GroundPest>() != null || other.GetComponent<FlyingPest>() != null;
            target.OnHitByBullet(_ammoType);
            if (isPest)
            {
                RewardPestKill();
            }

            SpawnHitEffect();
            Destroy(gameObject);
            return;
        }

        // プレイヤー自身・ほかの弾・ゴールなどのトリガーは素通りする
        if (other.isTrigger || other.CompareTag("Player")) return;
        // トリガーではないもの（床）に当たったら、演出を出して消える
        _hasHit = true;
        SpawnHitEffect();
        Destroy(gameObject);
    }

    /// <summary>
    /// 弾を発射する（種類・初速・色・重力の強さを決める）
    /// </summary>
    public void Launch(AmmoType ammoType, Vector2 velocity, Color color, float gravityScale)
    {
        _ammoType = ammoType;
        _rb.gravityScale = gravityScale;
        _rb.linearVelocity = velocity;
        if (_spriteRenderer != null)
        {
            _spriteRenderer.color = color;
        }
    }

    public void Pause()
    {
        _isPaused = true;
        _savedVelocity = _rb.linearVelocity;
        _rb.simulated = false;
    }

    public void Resume()
    {
        if (!_isPaused) return;     // 止まっていないのに呼ばれたときは何もしない
        _isPaused = false;
        _rb.simulated = true;
        _rb.linearVelocity = _savedVelocity;
    }

    /// <summary>
    /// 害獣を倒したごほうびに肥料をもらい、その場所に「肥料 +1」を出す（害獣は1発で倒れる）
    /// </summary>
    private void RewardPestKill()
    {
        // 先に撃破の音を鳴らす（このあとの「肥料 +1」で購入の音が重ならないようにするため）
        GameAudioController audio = FindFirstObjectByType<GameAudioController>();
        if (audio != null)
        {
            audio.PlayPestKill();
        }

        GameEvents.RaiseAmmoRefilled(AmmoType.Fertilizer, _pestRewardFertilizer);
        HarvestPopupSpawner popupSpawner = FindFirstObjectByType<HarvestPopupSpawner>();
        if (popupSpawner != null)
        {
            popupSpawner.ShowPopup("肥料 +" + _pestRewardFertilizer, _pestRewardColor, transform.position);
        }
    }

    /// <summary>
    /// 当たった場所に、弾の色の演出を1回出す
    /// </summary>
    private void SpawnHitEffect()
    {
        if (_hitEffectPrefab == null) return;
        GameObject effect = Instantiate(_hitEffectPrefab, transform.position, Quaternion.identity);
        // 演出に色を変える仕組み（OneShotSpriteEffect）があれば、弾と同じ色にする
        if (_spriteRenderer != null && effect.TryGetComponent<OneShotSpriteEffect>(out OneShotSpriteEffect oneShot))
        {
            oneShot.SetColor(_spriteRenderer.color);
        }

        // 多角形の破片の演出（PolygonImpactEffect）なら、破片を弾と同じ色にする
        if (_spriteRenderer != null && effect.TryGetComponent<PolygonImpactEffect>(out PolygonImpactEffect polygonEffect))
        {
            polygonEffect.SetColor(_spriteRenderer.color);
        }
    }
}
