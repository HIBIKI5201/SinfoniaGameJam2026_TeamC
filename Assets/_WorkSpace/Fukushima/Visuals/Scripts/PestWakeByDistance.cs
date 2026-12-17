using SymphonyFramework.FermataModule;
using UnityEngine;

/// <summary>
/// 害獣を、プレイヤーが近づくまでその場で待たせる
/// 生まれたときに移動のスクリプトを止めておき、プレイヤーが _wakeDistance 以内に来たら1回だけ動かし始める
/// ※止めている間も当たり判定は残るので、遠くから撃って倒すこともできる
/// </summary>
public class PestWakeByDistance : MonoBehaviour, IGameplayPausable
{
    [Tooltip("止めておく移動のスクリプト（GroundPest / FlyingPest をここに入れる）")]
    [SerializeField] private MonoBehaviour _mover;
    [Tooltip("プレイヤーがこの距離（横方向）まで近づいたら動き出す")]
    [SerializeField] private float _wakeDistance = 13f;

    /// <summary>プレイヤーの位置（最初に1回だけ探して覚えておく）</summary>
    private Transform _player;
    /// <summary>もう動き出したか</summary>
    private bool _isAwake = false;
    /// <summary>ポーズ中か</summary>
    private bool _isPaused = false;

    private void Awake()
    {
        // 生まれた直後は動かないようにする
        if (_mover != null)
        {
            _mover.enabled = false;
        }
    }

    private void OnEnable()
    {
        Fermata.Register(this);
    }

    private void OnDisable()
    {
        Fermata.Unregister(this);
    }

    private void Update()
    {
        if (_isAwake || _isPaused || _mover == null) return;

        if (_player == null)
        {
            // プレイヤーには PlayerAutoRunner が付いているので、それを目印に探す
            PlayerAutoRunner runner = FindFirstObjectByType<PlayerAutoRunner>();
            if (runner == null) return;
            _player = runner.transform;
        }

        // 害獣はプレイヤーの右にいるので「害獣の x − プレイヤーの x」が近さになる
        float distance = transform.position.x - _player.position.x;
        if (distance <= _wakeDistance)
        {
            _isAwake = true;
            _mover.enabled = true;
        }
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
