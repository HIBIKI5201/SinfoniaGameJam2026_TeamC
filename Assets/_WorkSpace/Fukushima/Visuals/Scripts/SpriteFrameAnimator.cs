using SymphonyFramework.FermataModule;
using UnityEngine;

/// <summary>
/// スプライトを決めた順番に切り替えて、パラパラ漫画のように動かすクラス
/// （ブタの走り・コウモリの羽ばたき・ゴールの旗のなびきなど）
/// ※ポーズ中はコマ送りを止める
/// </summary>
[RequireComponent(typeof(SpriteRenderer))]
public class SpriteFrameAnimator : MonoBehaviour, IGameplayPausable
{
    [Tooltip("順番に表示するスプライト")]
    [SerializeField] private Sprite[] _frames;
    [Tooltip("1秒あたりのコマ数")]
    [SerializeField] private float _fps = 12f;
    [Tooltip("最後のコマのあと、最初のコマに戻ってくり返すか")]
    [SerializeField] private bool _loop = true;
    [Tooltip("くり返さないとき、最後のコマのあとにこの GameObject を消すか")]
    [SerializeField] private bool _destroyOnEnd = false;

    private SpriteRenderer _spriteRenderer;
    /// <summary>今表示しているコマの番号</summary>
    private int _frameIndex = 0;
    /// <summary>今のコマを表示してからの時間（秒）</summary>
    private float _timer = 0f;
    /// <summary>ポーズ中か</summary>
    private bool _isPaused = false;
    /// <summary>くり返さないアニメが最後まで進んだか</summary>
    private bool _isFinished = false;

    private void Awake()
    {
        _spriteRenderer = GetComponent<SpriteRenderer>();
        ShowFrame(0);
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
        if (_isPaused || _isFinished || _frames == null || _frames.Length == 0 || _fps <= 0f) return;
        _timer += Time.deltaTime;
        float frameTime = 1f / _fps;
        if (_timer < frameTime) return;
        // 1コマぶんの時間がたったら次のコマへ進める
        _timer -= frameTime;
        int nextIndex = _frameIndex + 1;
        if (nextIndex >= _frames.Length)
        {
            if (_loop)
            {
                nextIndex = 0;
            }
            else
            {
                _isFinished = true;
                if (_destroyOnEnd)
                {
                    Destroy(gameObject);
                }

                return;
            }
        }

        ShowFrame(nextIndex);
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
    /// 指定した番号のコマを表示する
    /// </summary>
    private void ShowFrame(int index)
    {
        if (_frames == null || index >= _frames.Length) return;
        _frameIndex = index;
        _spriteRenderer.sprite = _frames[index];
    }
}
