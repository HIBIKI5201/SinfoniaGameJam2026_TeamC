using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 逃げられた害獣の数だけ、育っている畑をランダムに空（Empty）へ戻すクラス
/// </summary>
public class StageFieldDamageApplier : MonoBehaviour
{
    [Tooltip("被害を受ける畑（空なら子オブジェクトから自動で集める）")]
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
    /// 育っている（空ではない）畑の数を返す
    /// </summary>
    public int CountGrownPlots()
    {
        return GetGrownPlots().Count;
    }

    /// <summary>
    /// 逃げられた害獣の数から、実際に被害を受ける畑の数を返す（ショップの表示用。畑はまだ減らさない）
    /// </summary>
    public int PreviewDamageCount(int escapedPestCount)
    {
        return Mathf.Min(CountGrownPlots(), Mathf.Max(0, escapedPestCount));
    }

    /// <summary>
    /// 育っている畑からランダムに最大 escapedPestCount マスを選んで空に戻し、実際に戻した数を返す
    /// </summary>
    public int ApplyPestDamage(int escapedPestCount)
    {
        List<FarmPlot> grownPlots = GetGrownPlots();
        int damageCount = Mathf.Min(grownPlots.Count, Mathf.Max(0, escapedPestCount));
        for (int i = 0; i < damageCount; i++)
        {
            // 残っている候補からランダムに1つ選び、選んだものは候補から外す（同じ畑を2回選ばない）
            int randomIndex = Random.Range(0, grownPlots.Count);
            grownPlots[randomIndex].ResetState();
            SpawnDamagedMarker(grownPlots[randomIndex]);
            grownPlots.RemoveAt(randomIndex);
        }

        Debug.Log($"[StageFieldDamageApplier] 逃げた害獣 {escapedPestCount}体 → 畑 {damageCount}マスが被害を受けました");
        return damageCount;
    }

    /// <summary>
    /// 荒らされた畑の上に「荒らされた跡」の目印を置く（自分の子として作る）
    /// </summary>
    private void SpawnDamagedMarker(FarmPlot plot)
    {
        if (_damagedMarkerPrefab == null) return;
        DamagedPlotMarker marker = Instantiate(_damagedMarkerPrefab, plot.transform.position + _markerOffset, Quaternion.identity, transform);
        marker.Setup(plot);
    }

    /// <summary>
    /// 育っている（空ではない）畑だけを集めたリストを作る
    /// </summary>
    private List<FarmPlot> GetGrownPlots()
    {
        List<FarmPlot> grownPlots = new List<FarmPlot>();
        if (_farmPlots == null) return grownPlots;
        foreach (FarmPlot plot in _farmPlots)
        {
            if (plot != null && plot.PlotState != PlotState.Empty)
            {
                grownPlots.Add(plot);
            }
        }

        return grownPlots;
    }
}
