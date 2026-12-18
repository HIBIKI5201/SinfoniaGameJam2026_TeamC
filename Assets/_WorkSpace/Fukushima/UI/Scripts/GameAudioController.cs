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
    [Tooltip("シーン開始時に BGM を流すか")]
    [SerializeField] private bool _playBgmOnStart = true;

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

    /// <summary>前回の HP（減ったときだけダメージ音を鳴らすため。-1 = まだ受け取っていない）</summary>
    private int _lastHp = -1;
    /// <summary>前回リロード中だったか（リロードの始まりだけ音を鳴らすため）</summary>
    private bool _wasReloading = false;
    /// <summary>このオブジェクトが BGM を流し始めたか</summary>
    private bool _isPlayingBgm = false;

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
        if (_playBgmOnStart)
        {
            PlayBgm();
        }
    }

    private void OnDestroy()
    {
        // シーンが変わったら、自分が流した BGM を止める
        if (_isPlayingBgm && TryGetSource(AudioGroupTypeEnum.BGM, out AudioSource source))
        {
            source.Stop();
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

    private void HandleCropHarvested(int rewardAmount, Vector3 worldPos)
    {
        PlaySe(_harvestSe);
    }

    private void HandleAmmoRefilled(AmmoType type, int amount)
    {
        // 弾の補充は、ショップで買ったときと、害獣を倒して肥料をもらったときに来る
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
    /// 効果音を1回鳴らす（音が空なら何もしない）
    /// </summary>
    private void PlaySe(AudioClip clip)
    {
        if (clip == null)
        {
            return;
        }

        if (!TryGetSource(AudioGroupTypeEnum.SE, out AudioSource source))
        {
            return;
        }

        source.PlayOneShot(clip);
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
