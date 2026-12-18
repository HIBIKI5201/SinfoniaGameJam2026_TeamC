using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 逃げられた害獣の数だけ、畑を「荒らされた畑」にするクラス
/// ・荒らされた畑は二度と種をまけない（見た目もずっと残る）
/// ・育っている畑を優先して荒らし、足りなければ、まだ荒らされていない空の畑も荒らす
/// ・種をまける畑が 0 マスになったらゲームオーバー（判定は GameFlowManager が CountAvailablePlots で行う）
/// </summary>
public class StageFieldDamageApplier : MonoBehaviour
{
    [Tooltip("被害を受ける畑（空なら、このオブジェクトの子から FarmPlot を自動で全部集める）")]
    [SerializeField] private FarmPlot[] _farmPlots;
    [Tooltip("荒らされた畑の上に置く目印（DamagedPlotMarker。空なら置かない）")]
    [SerializeField] private DamagedPlotMarker _damagedMarkerPrefab;
    [Tooltip("畑の位置から、目印をどれだけずらして置くか")]
    [SerializeField] private Vector3 _markerOffset = new Vector3(0f, 0.1f, 0f);

    private void Awake()
    {
        // インスペクターで指定していなければ、子オブジェクトの畑を全部集める
        if (_farmPlots == null || _farmPlots.Length == 0)
        {
            _farmPlots = GetComponentsInChildren<FarmPlot>();
        }
    }

    /// <summary>
    /// まだ種をまける畑（荒らされておらず、岩も置かれていない畑）の数を返す
    /// </summary>
    public int CountAvailablePlots()
    {
        return GetAvailablePlots().Count;
    }

    /// <summary>
    /// 逃げられた害獣の数から、実際に荒らされる畑の数を返す（ショップの表示用。畑はまだ荒らさない）
    /// ※種をまける畑の数が上限
    /// </summary>
    public int PreviewDamageCount(int escapedPestCount)
    {
        return Mathf.Min(CountAvailablePlots(), Mathf.Max(0, escapedPestCount));
    }

    /// <summary>
    /// 最大 escapedPestCount マスの畑を荒らし、実際に荒らした数を返す
    /// ・育っている畑（空ではない畑）を先に、ランダムに選ぶ
    /// ・足りなければ、まだ荒らされていない空の畑からランダムに選ぶ
    /// </summary>
    public int ApplyPestDamage(int escapedPestCount)
    {
        List<FarmPlot> growingPlots = new List<FarmPlot>();
        List<FarmPlot> emptyPlots = new List<FarmPlot>();
        foreach (FarmPlot plot in GetAvailablePlots())
        {
            if (plot.PlotState != PlotState.Empty)
            {
                growingPlots.Add(plot);
            }
            else
            {
                emptyPlots.Add(plot);
            }
        }

        int damageCount = Mathf.Min(growingPlots.Count + emptyPlots.Count, Mathf.Max(0, escapedPestCount));
        for (int i = 0; i < damageCount; i++)
        {
            // 育っている畑が残っているあいだは、そちらから選ぶ。なくなったら空の畑から選ぶ
            List<FarmPlot> candidates = growingPlots.Count > 0 ? growingPlots : emptyPlots;
            // 残っている候補からランダムに1つ選び、選んだものは候補から外す（同じ畑を2回選ばない）
            int randomIndex = Random.Range(0, candidates.Count);
            FarmPlot target = candidates[randomIndex];
            target.MarkRuined();
            SpawnDamagedMarker(target);
            candidates.RemoveAt(randomIndex);
        }

        Debug.Log($"[StageFieldDamageApplier] 逃げた害獣 {escapedPestCount}体 → 畑 {damageCount}マスが荒らされました（残り使える畑 {CountAvailablePlots()}マス）");
        return damageCount;
    }

    /// <summary>
    /// 荒らされた畑の上に「荒廃した畑」の目印を置く（自分の子として作る。ずっと残る）
    /// </summary>
    private void SpawnDamagedMarker(FarmPlot plot)
    {
        if (_damagedMarkerPrefab == null) return;
        Instantiate(_damagedMarkerPrefab, plot.transform.position + _markerOffset, Quaternion.identity, transform);
    }

    /// <summary>
    /// まだ種をまける畑（荒らされておらず、岩も置かれていない畑）だけを集めたリストを作る
    /// </summary>
    private List<FarmPlot> GetAvailablePlots()
    {
        List<FarmPlot> availablePlots = new List<FarmPlot>();
        if (_farmPlots == null) return availablePlots;
        foreach (FarmPlot plot in _farmPlots)
        {
            if (plot != null && plot.CanPlantSeed)
            {
                availablePlots.Add(plot);
            }
        }

        return availablePlots;
    }
}
