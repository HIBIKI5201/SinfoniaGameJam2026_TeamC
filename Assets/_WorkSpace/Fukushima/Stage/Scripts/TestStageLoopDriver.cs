using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Test_StageLoop シーン専用。キーボードで畑・害獣・ゴール・次の周を操作して、周回の流れを確かめるドライバ
/// 1/2/3=全部の畑に 種/水/肥料 を当てる K=害獣を1体撃破 G=プレイヤーをゴール手前へ移動 N=次の周へ
/// </summary>
public class TestStageLoopDriver : MonoBehaviour
{
    [Header("参照（空なら自動で探す）")]
    [Tooltip("動かすプレイヤー（DummyPlayer）")]
    [SerializeField] private Transform _player;
    [Tooltip("ゴール地点（GoalTrigger の Transform）")]
    [SerializeField] private Transform _goal;
    [Tooltip("害獣を出している LapPestSpawner")]
    [SerializeField] private LapPestSpawner _pestSpawner;
    [Tooltip("テストで弾を当てる畑")]
    [SerializeField] private FarmPlot[] _farmPlots;

    [Header("テストの値")]
    [Tooltip("G キーでプレイヤーを置く位置（ゴールの何マス手前か）")]
    [SerializeField] private float _goalApproachDistance = 1.5f;

    /// <summary>プレイヤーのスタート位置（次の周が始まったらここへ戻す）</summary>
    private Vector3 _playerStartPosition;

    private void Awake()
    {
        if (_goal == null)
        {
            GoalTrigger goalTrigger = FindFirstObjectByType<GoalTrigger>();
            if (goalTrigger != null)
            {
                _goal = goalTrigger.transform;
            }
        }

        if (_pestSpawner == null)
        {
            _pestSpawner = FindFirstObjectByType<LapPestSpawner>();
        }

        if (_farmPlots == null || _farmPlots.Length == 0)
        {
            _farmPlots = FindObjectsByType<FarmPlot>(FindObjectsSortMode.None);
        }

        if (_player != null)
        {
            _playerStartPosition = _player.position;
        }
    }

    private void OnEnable()
    {
        GameEvents.OnLapChanged += HandleLapChanged;
    }

    private void OnDisable()
    {
        GameEvents.OnLapChanged -= HandleLapChanged;
    }

    private void Start()
    {
        Debug.Log("[TestStageLoop] 1/2/3=畑に種/水/肥料  K=害獣を1体撃破  G=ゴール手前へ移動  N=次の周へ");
    }

    private void Update()
    {
        if (Keyboard.current == null) return;
        if (Keyboard.current.digit1Key.wasPressedThisFrame)
        {
            HitAllPlots(AmmoType.Seed);
        }

        if (Keyboard.current.digit2Key.wasPressedThisFrame)
        {
            HitAllPlots(AmmoType.Water);
        }

        if (Keyboard.current.digit3Key.wasPressedThisFrame)
        {
            HitAllPlots(AmmoType.Fertilizer);
        }

        if (Keyboard.current.kKey.wasPressedThisFrame)
        {
            DefeatOnePest();
        }

        if (Keyboard.current.gKey.wasPressedThisFrame)
        {
            MovePlayerNearGoal();
        }

        if (Keyboard.current.nKey.wasPressedThisFrame)
        {
            RequestNextLap();
        }
    }

    /// <summary>
    /// 全部の畑に、指定した弾が当たったことにする
    /// </summary>
    public void HitAllPlots(AmmoType ammoType)
    {
        foreach (FarmPlot plot in _farmPlots)
        {
            if (plot != null)
            {
                plot.OnHitByBullet(ammoType);
            }
        }

        Debug.Log($"[TestStageLoop] 全部の畑に {ammoType} を当てました");
    }

    /// <summary>
    /// 生きている害獣を1体撃破する（弾が当たったことにする）
    /// </summary>
    public void DefeatOnePest()
    {
        if (_pestSpawner == null) return;
        GameObject pest = _pestSpawner.FindAlivePest();
        if (pest == null)
        {
            Debug.Log("[TestStageLoop] 生きている害獣がいません");
            return;
        }

        if (pest.TryGetComponent<IBulletTarget>(out IBulletTarget target))
        {
            target.OnHitByBullet(AmmoType.Seed);
            Debug.Log($"[TestStageLoop] {pest.name} を撃破しました");
        }
    }

    /// <summary>
    /// プレイヤーをゴールの少し手前に移動する（そのまま歩いてゴールに入る）
    /// </summary>
    public void MovePlayerNearGoal()
    {
        if (_player == null || _goal == null) return;
        _player.position = new Vector3(_goal.position.x - _goalApproachDistance, _player.position.y, _player.position.z);
    }

    /// <summary>
    /// ショップの「NEXT LAP」と同じ通知を出す
    /// </summary>
    public void RequestNextLap()
    {
        GameEvents.RaiseNextLapRequested();
    }

    /// <summary>
    /// 次の周が始まったら、プレイヤーをスタート位置へ戻す
    /// ※本番ではプレイヤー担当（またはステージ側）がこの役をする必要がある
    /// </summary>
    private void HandleLapChanged(int currentLap, int maxLap)
    {
        if (_player != null)
        {
            _player.position = _playerStartPosition;
        }
    }
}
