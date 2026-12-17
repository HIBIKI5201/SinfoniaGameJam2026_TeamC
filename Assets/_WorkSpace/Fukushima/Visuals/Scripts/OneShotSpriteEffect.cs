using SymphonyFramework.FermataModule;
using UnityEngine;

/// <summary>
/// 1回だけ再生して自分で消える演出（着弾・収穫のしぶき）
/// ※1コマ = 子の GameObject 1つ。子を順番に1つずつ表示して、最後のコマのあとに消える
/// ※素材の1コマが複数のパーツに分かれているので、1コマぶんのパーツを1つの子にまとめてある
/// ※ポーズ中はコマ送りを止める
/// </summary>
public class OneShotSpriteEffect : MonoBehaviour, IGameplayPausable
{
    [Tooltip("順番に表示するコマ（子の GameObject。上から順に再生）")]
    [SerializeField] private GameObject[] _frames;
    [Tooltip("1秒あたりのコマ数")]
    [SerializeField] private float _fps = 24f;

    /// <summary>今表示しているコマの番号</summary>
    private int _frameIndex = 0;
    /// <summary>今のコマを表示してからの時間（秒）</summary>
    private float _timer = 0f;
    /// <summary>ポーズ中か</summary>
    private bool _isPaused = false;

    private void Awake()
    {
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
        if (_isPaused || _fps <= 0f) return;
        _timer += Time.deltaTime;
        float frameTime = 1f / _fps;
        if (_timer < frameTime) return;
        // 1コマぶんの時間がたったら次のコマへ。最後まで来たら消える
        _timer -= frameTime;
        if (_frameIndex + 1 >= _frames.Length)
        {
            Destroy(gameObject);
            return;
        }

        ShowFrame(_frameIndex + 1);
    }

    /// <summary>
    /// しぶきの色を変える（白い部分がこの色になり、ほかの部分はこの色が混ざる）
    /// </summary>
    public void SetColor(Color color)
    {
        foreach (SpriteRenderer part in GetComponentsInChildren<SpriteRenderer>(true))
        {
            part.color = color;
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

    /// <summary>
    /// 指定した番号のコマだけを表示する
    /// </summary>
    private void ShowFrame(int index)
    {
        _frameIndex = index;
        for (int i = 0; i < _frames.Length; i++)
        {
            _frames[i].SetActive(i == index);
        }
    }
}
