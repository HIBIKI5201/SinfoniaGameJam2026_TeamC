using UnityEngine;

public enum PlotState
{
    Empty,   // 空
    Seeded,  // 種
    Sprout,  // 芽
    Grown    // 成長
}

public class FarmPlot : MonoBehaviour, IBulletTarget
{
    public PlotState PlotState => _plotState;
    private PlotState _plotState = PlotState.Empty;
    private int _amount = 500;

    /// <summary>種まきしてから、水を当てた回数</summary>
    private int _waterHitCount = 0;

    /// <summary>種まきしてから、水を当てた回数（ゲージの表示に使う）</summary>
    public int WaterHitCount => _waterHitCount;
    /// <summary>完全に育つまでに水を当てる回数（ゲージの表示に使う。数字は GameBalance で決める）</summary>
    public int WaterHitsToGrow => GameBalance.Instance.WaterHitsToGrow;

    /// <summary>害獣に荒らされて、もう種をまけない畑か（一度荒らされたら元に戻らない）</summary>
    private bool _isRuined = false;

    /// <summary>害獣に荒らされた畑か</summary>
    public bool IsRuined => _isRuined;
    /// <summary>種をまける畑か（荒らされておらず、岩も置かれていない）</summary>
    public bool CanPlantSeed => !_isRuined && !IsBlockedByRock();

    public void ResetState()
    {
        _plotState = PlotState.Empty;
        _waterHitCount = 0;
        GetComponent<SpriteRenderer>().color = Color.white;
    }

    /// <summary>
    /// 害獣に荒らされた畑にする（作物は消え、この畑には二度と種をまけない）
    /// </summary>
    public void MarkRuined()
    {
        _isRuined = true;
        ResetState();
    }

    /// <summary>
    /// 弾ヒット時
    /// 空の畑：種で種まき（荒らされた畑・岩が置かれた畑にはまけない）
    /// 種・芽の畑：水なら1回分育つ（GameBalance の水の回数で完全に育つ）、肥料なら1発で完全に育つ
    /// 育ち切った畑：弾では何も起きない（収穫はプレイヤーが触れたときだけ）
    /// ※岩が置かれている畑には種をまけない
    /// </summary>
    /// <param name="ammoType">当たった弾のAmmoType</param>
    public void OnHitByBullet(AmmoType ammoType)
    {
        switch (_plotState)
        {
            case PlotState.Empty:
                if (ammoType == AmmoType.Seed && CanPlantSeed)
                {
                    _waterHitCount = 0;
                    _plotState = PlotState.Seeded;
                }
                break;
            case PlotState.Seeded:
            case PlotState.Sprout:
                if (ammoType == AmmoType.Water)
                {
                    AddWater();
                }
                else if (ammoType == AmmoType.Fertilizer)
                {
                    _waterHitCount = WaterHitsToGrow;
                    _plotState = PlotState.Grown;
                }
                break;
        }

        GetComponent<SpriteRenderer>().color = GetStateColor(_plotState);
    }

    /// <summary>
    /// プレイヤーが育ち切った畑に触れたら収穫する
    /// ※育っている途中にプレイヤーが上にいて、そこで育ち切ったときも収穫できるよう Stay を使う
    /// </summary>
    private void OnTriggerStay2D(Collider2D other)
    {
        if (_plotState != PlotState.Grown) return;
        // プレイヤーかどうか（ダメージを受ける窓口を持っている or Player タグ。GoalTrigger と同じ見分け方）
        bool isPlayer = other.TryGetComponent<IPlayerDamageable>(out _) || other.CompareTag("Player");
        if (!isPlayer) return;
        Harvest();
    }

    /// <summary>
    /// この畑の上に岩が置かれているか（岩の真ん中が、畑の横幅の中にあれば「置かれている」とする）
    /// ※岩がある畑の作物はプレイヤーが取りに行けないので、種をまけないようにするために使う
    /// </summary>
    private bool IsBlockedByRock()
    {
        Bounds plotBounds = GetComponent<Collider2D>().bounds;
        foreach (RockObstacle rock in FindObjectsByType<RockObstacle>(FindObjectsSortMode.None))
        {
            float rockX = rock.transform.position.x;
            if (rockX >= plotBounds.min.x && rockX <= plotBounds.max.x)
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>
    /// 収穫する（畑を空に戻して、収穫のイベントを出す）
    /// </summary>
    private void Harvest()
    {
        ResetState();
        GameEvents.RaiseCropHarvested(_amount, transform.position);
    }

    /// <summary>
    /// 水を1回分あげる。必要な回数の半分で芽が出て、全部当てたら完全に育つ
    /// </summary>
    private void AddWater()
    {
        _waterHitCount = Mathf.Min(_waterHitCount + 1, WaterHitsToGrow);

        if (_waterHitCount >= WaterHitsToGrow)
        {
            _plotState = PlotState.Grown;
        }
        else if (_waterHitCount * 2 >= WaterHitsToGrow)
        {
            _plotState = PlotState.Sprout;
        }
    }

    /// <summary>
    /// 状態ごとの色（見た目は FarmPlotVisual がドット絵で出すので、確認用）
    /// </summary>
    private Color GetStateColor(PlotState state)
    {
        switch (state)
        {
            case PlotState.Seeded:
                return Color.black;
            case PlotState.Sprout:
                return Color.red;
            case PlotState.Grown:
                return Color.blue;
            default:
                return Color.white;
        }
    }
}
