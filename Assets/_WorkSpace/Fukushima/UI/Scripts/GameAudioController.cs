using SymphonyFramework.Exceptions;
using SymphonyFramework.SonorityModule;
using UnityEngine;

/// <summary>
/// ゲーム中の BGM・効果音を、GameEvents に合わせて Sonority で鳴らすクラス
/// ※AudioClip が空のスロットは何もしない（音素材は後から入れる）
/// </summary>
public class GameAudioController : MonoBehaviour
{
    [Header("BGM")]
    [Tooltip("このシーンで流す BGM（空なら流さない）")]
    [SerializeField] private AudioClip _bgmClip;
    [Tooltip("BGM の音量（0〜1）。プレハブで変えると全シーンに効く。Play 中に動かすとすぐ反映される")]
    [SerializeField, Range(0f, 1f)] private float _bgmVolume = 0.7f;
    [Tooltip("シーン開始時に BGM を流すか")]
    [SerializeField] private bool _playBgmOnStart = true;
    [Tooltip("クリアしていたら、BGM の前に1回だけ流すファンファーレ（リザルト画面用。空なら流さない）")]
    [SerializeField] private AudioClip _clearFanfare;

    [Header("効果音（SE）")]
    [Tooltip("作物を収穫したときの音")]
    [SerializeField] private AudioClip _harvestSe;
    [Tooltip("ショップで弾を買ったときの音")]
    [SerializeField] private AudioClip _buySe;
    [Tooltip("弾を切り替えたときの音")]
    [SerializeField] private AudioClip _switchSe;
    [Tooltip("リロードを始めたときの音")]
    [SerializeField] private AudioClip _reloadSe;
    [Tooltip("プレイヤーがダメージを受けたときの音")]
    [SerializeField] private AudioClip _damageSe;
    [Tooltip("UI ボタンを押したときの音（ボタンの OnClick から PlayUiClick を呼ぶ）")]
    [SerializeField] private AudioClip _uiClickSe;

    [Header("射撃・撃破の音")]
    [Tooltip("弾を撃ったときの音（並び順は Seed / Water / Fertilizer）")]
    [SerializeField] private AudioClip[] _shotSes = new AudioClip[3];
    [Tooltip("撃った音の大きさ（連射するので少し小さめ。0〜1）")]
    [SerializeField, Range(0f, 1f)] private float _shotVolume = 0.5f;
    [Tooltip("害獣を倒したときの音（ドンと当たる音）")]
    [SerializeField] private AudioClip _pestKillSe;
    [Tooltip("害獣を倒したときに、いっしょに重ねて鳴らす音（キラッと上がる音）")]
    [SerializeField] private AudioClip _pestKillSubSe;
    [Tooltip("重ねる音の大きさ（0〜1）")]
    [SerializeField, Range(0f, 1f)] private float _pestKillSubVolume = 0.7f;

    /// <summary>前回の HP（減ったときだけダメージ音を鳴らすため。-1 = まだ受け取っていない）</summary>
    private int _lastHp = -1;
    /// <summary>前回リロード中だったか（リロードの始まりだけ音を鳴らすため）</summary>
    private bool _wasReloading = false;
    /// <summary>このオブジェクトが BGM を流し始めたか</summary>
    private bool _isPlayingBgm = false;
    /// <summary>最後に害獣を倒したフレーム（同じフレームの「肥料 +1」では購入の音を鳴らさないため）</summary>
    private int _lastPestKillFrame = -1;

    private void OnEnable()
    {
        GameEvents.OnCropHarvested += HandleCropHarvested;
        GameEvents.OnAmmoRefilled += HandleAmmoRefilled;
        GameEvents.OnAmmoSelected += HandleAmmoSelected;
        GameEvents.OnReloadStateChanged += HandleReloadStateChanged;
        GameEvents.OnPlayerHpChanged += HandlePlayerHpChanged;
    }

    private void OnDisable()
    {
        GameEvents.OnCropHarvested -= HandleCropHarvested;
        GameEvents.OnAmmoRefilled -= HandleAmmoRefilled;
        GameEvents.OnAmmoSelected -= HandleAmmoSelected;
        GameEvents.OnReloadStateChanged -= HandleReloadStateChanged;
        GameEvents.OnPlayerHpChanged -= HandlePlayerHpChanged;
    }

    private void Start()
    {
        if (!_playBgmOnStart)
        {
            return;
        }

        // クリアしてリザルト画面に来たときは、ファンファーレを鳴らし終わってから BGM を流す
        if (_clearFanfare != null && GameResultData.IsCleared)
        {
            PlaySe(_clearFanfare, _bgmVolume);   // ファンファーレも曲なので BGM と同じ音量にする
            Invoke(nameof(PlayBgm), _clearFanfare.length);
            return;
        }

        PlayBgm();
    }

    private void OnDestroy()
    {
        // シーンが変わったら、自分が流した BGM を止める
        // ※シーン切り替えでは「次のシーンが先に始まってから、前のシーンが消える」ので、
        //   次のシーンがもう別の BGM に替えていたら止めない（止めると次のシーンの BGM が消える）
        if (_isPlayingBgm && TryGetSource(AudioGroupTypeEnum.BGM, out AudioSource source)
            && source.clip == _bgmClip)
        {
            source.Stop();
        }
    }

    /// <summary>
    /// Inspector で値を変えたときに呼ばれる。Play 中なら BGM の音量をすぐ変える
    /// </summary>
    private void OnValidate()
    {
        if (!Application.isPlaying || !_isPlayingBgm)
        {
            return;
        }

        if (TryGetSource(AudioGroupTypeEnum.BGM, out AudioSource source))
        {
            source.volume = _bgmVolume;
        }
    }

    /// <summary>
    /// BGM を最初から流す
    /// </summary>
    public void PlayBgm()
    {
        if (_bgmClip == null)
        {
            return;
        }

        if (!TryGetSource(AudioGroupTypeEnum.BGM, out AudioSource source))
        {
            return;
        }

        source.clip = _bgmClip;
        source.loop = true;     // BGM は最後まで流れたら最初に戻ってくり返す
        source.volume = _bgmVolume;
        source.Play();
        _isPlayingBgm = true;
    }

    /// <summary>
    /// UI ボタンのクリック音を鳴らす（ボタンの OnClick に登録して使う）
    /// </summary>
    public void PlayUiClick()
    {
        PlaySe(_uiClickSe);
    }

    /// <summary>
    /// 弾を撃ったときの音を鳴らす（ParabolicShooter から呼ぶ）
    /// </summary>
    public void PlayShot(AmmoType ammoType)
    {
        int index = (int)ammoType;
        if (index < _shotSes.Length)
        {
            PlaySe(_shotSes[index], _shotVolume);
        }
    }

    /// <summary>
    /// 害獣を倒したときの音を鳴らす（Bullet から呼ぶ）。2つの音を重ねて気持ちよくする
    /// </summary>
    public void PlayPestKill()
    {
        PlaySe(_pestKillSe);
        PlaySe(_pestKillSubSe, _pestKillSubVolume);
        _lastPestKillFrame = Time.frameCount;
    }

    private void HandleCropHarvested(int rewardAmount, Vector3 worldPos)
    {
        PlaySe(_harvestSe);
    }

    private void HandleAmmoRefilled(AmmoType type, int amount)
    {
        // 弾の補充は、ショップで買ったときと、害獣を倒して肥料をもらったときに来る
        // 害獣を倒したときは撃破の音を鳴らしているので、購入の音は鳴らさない
        if (Time.frameCount == _lastPestKillFrame)
        {
            return;
        }

        PlaySe(_buySe);
    }

    private void HandleAmmoSelected(AmmoType selected)
    {
        PlaySe(_switchSe);
    }

    private void HandleReloadStateChanged(AmmoType type, bool isReloading, float progress)
    {
        // 「リロードしていない → リロード中」に変わった瞬間だけ鳴らす
        if (isReloading && !_wasReloading)
        {
            PlaySe(_reloadSe);
        }

        _wasReloading = isReloading;
    }

    private void HandlePlayerHpChanged(int currentHp, int maxHp)
    {
        // HP が前より減ったときだけダメージ音を鳴らす
        if (_lastHp >= 0 && currentHp < _lastHp)
        {
            PlaySe(_damageSe);
        }
        else if (_lastHp >= 0 && currentHp > _lastHp)
        {
            // HP が増えるのはショップで体力回復を買ったときなので、購入の音を鳴らす
            PlaySe(_buySe);
        }

        _lastHp = currentHp;
    }

    /// <summary>
    /// 効果音を1回、ふつうの大きさで鳴らす（音が空なら何もしない）
    /// </summary>
    private void PlaySe(AudioClip clip)
    {
        PlaySe(clip, 1f);
    }

    /// <summary>
    /// 効果音を1回、volume の大きさ（0〜1）で鳴らす（音が空なら何もしない）
    /// </summary>
    private void PlaySe(AudioClip clip, float volume)
    {
        if (clip == null)
        {
            return;
        }

        if (!TryGetSource(AudioGroupTypeEnum.SE, out AudioSource source))
        {
            return;
        }

        source.PlayOneShot(clip, volume);
    }

    /// <summary>
    /// Sonority から BGM / SE 用の AudioSource をもらう（もらえなければ false）
    /// </summary>
    private bool TryGetSource(AudioGroupTypeEnum group, out AudioSource source)
    {
        source = null;
        try
        {
            // Sonority のグループ名は AudioConfig の名前（"BGM" / "SE"）と同じ
            return Sonority.TryGetSource(group.ToString(), out source);
        }
        catch (NotInitializedException)
        {
            // Sonority が無効・未初期化でもゲームが止まらないようにする
            Debug.LogWarning("[Audio] Sonority が初期化されていないため音を鳴らせません");
            return false;
        }
    }
}
