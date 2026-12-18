using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 周回ごとに害獣（地上・飛行）をランダムな数・位置に出し、撃ち漏らした数を数えるクラス
/// </summary>
public class LapPestSpawner : MonoBehaviour
{
    /// <summary>
    /// 1周ぶんの害獣の出現数（min〜max の間でランダム。max も含む）
    /// </summary>
    [System.Serializable]
    public struct LapPestWave
    {
        [Tooltip("地上害獣の最小数")]
        public int groundMin;
        [Tooltip("地上害獣の最大数（この数も含む）")]
        public int groundMax;
        [Tooltip("飛行害獣の最小数")]
        public int flyingMin;
        [Tooltip("飛行害獣の最大数（この数も含む）")]
        public int flyingMax;

        public LapPestWave(int groundMin, int groundMax, int flyingMin, int flyingMax)
        {
            this.groundMin = groundMin;
            this.groundMax = groundMax;
            this.flyingMin = flyingMin;
            this.flyingMax = flyingMax;
        }
    }

    [Header("周回ごとの出現数（要素0 = 1周目）")]
    [Tooltip("周回ごとの害獣の数。周回数が配列より多いときは最後の要素を使う")]
    [SerializeField] private LapPestWave[] _waves = new LapPestWave[]
    {
        new LapPestWave(2, 3, 0, 0),    // 1周目：地上だけ
        new LapPestWave(2, 3, 1, 1),    // 2周目：飛行が1体だけ出始める
        new LapPestWave(2, 4, 1, 2),    // 3周目
        new LapPestWave(3, 4, 2, 3),    // 4周目
        new LapPestWave(3, 5, 2, 3),    // 5周目
        new LapPestWave(4, 6, 3, 4),    // 6周目（通常モードの最終周）
    };

    [Header("エンドレスモード（配列より先の周回）")]
    [Tooltip("最後の要素より先の周回で、何周ごとに地上・飛行を1体ずつ増やすか")]
    [SerializeField] private int _endlessStepLaps = 2;
    [Tooltip("エンドレスで増やす数の上限（地上・飛行それぞれ、最後の要素から何体まで増やすか）")]
    [SerializeField] private int _endlessMaxExtra = 4;

    [Header("害獣のPrefab")]
    [Tooltip("地上害獣のPrefab（GroundPest）")]
    [SerializeField] private GameObject _groundPestPrefab;
    [Tooltip("飛行害獣のPrefab（FlyingPast）")]
    [SerializeField] private GameObject _flyingPestPrefab;

    [Header("出現させる範囲（ワールド座標）")]
    [Tooltip("スタート地点の X 座標")]
    [SerializeField] private float _startX = 0f;
    [Tooltip("ゴール地点の X 座標")]
    [SerializeField] private float _goalX = 36f;
    [Tooltip("スタート地点の近くに出さない距離（安全地帯）")]
    [SerializeField] private float _safeStartMargin = 8f;
    [Tooltip("ゴール手前に出さない距離")]
    [SerializeField] private float _safeGoalMargin = 3f;
    [Tooltip("地上害獣を出す Y 座標")]
    [SerializeField] private float _groundY = 0f;
    [Tooltip("飛行害獣を出す Y 座標の下限")]
    [SerializeField] private float _flyingMinY = 2.5f;
    [Tooltip("飛行害獣を出す Y 座標の上限")]
    [SerializeField] private float _flyingMaxY = 3.5f;
    [Tooltip("同じ種類の害獣どうしの X 方向の最低間隔")]
    [SerializeField] private float _minPestSpacing = 2f;
    [Tooltip("1体の置き場所を探すときの最大試行回数")]
    [SerializeField] private int _maxTryCount = 30;

    /// <summary>今の周回で出した害獣（撃破されると Destroy されて null になる）</summary>
    private List<GameObject> _spawnedPests = new List<GameObject>();

    private void OnEnable()
    {
        GameEvents.OnLapChanged += HandleLapChanged;
    }

    private void OnDisable()
    {
        GameEvents.OnLapChanged -= HandleLapChanged;
    }

    /// <summary>
    /// まだ生きている（撃破されていない）害獣の数を返す
    /// </summary>
    public int GetRemainingPestCount()
    {
        int count = 0;
        foreach (GameObject pest in _spawnedPests)
        {
            // 撃破された害獣は Destroy 済みなので == null になる
            if (pest != null)
            {
                count++;
            }
        }

        return count;
    }

    /// <summary>
    /// 生きている害獣を1体返す（いなければ null）。テストで撃破するときに使う
    /// </summary>
    public GameObject FindAlivePest()
    {
        foreach (GameObject pest in _spawnedPests)
        {
            if (pest != null)
            {
                return pest;
            }
        }

        return null;
    }

    /// <summary>
    /// 生きている害獣をすべて消して、リストを空にする
    /// </summary>
    public void ClearSpawnedPests()
    {
        foreach (GameObject pest in _spawnedPests)
        {
            if (pest != null)
            {
                Destroy(pest);
            }
        }

        _spawnedPests.Clear();
    }

    /// <summary>
    /// 周回が変わったら、前の周の害獣を消して新しい周の害獣を出す
    /// </summary>
    private void HandleLapChanged(int currentLap, int maxLap)
    {
        ClearSpawnedPests();
        if (_waves == null || _waves.Length == 0) return;  // 設定が無ければ何も出さない
        // 周回数を配列の番号にする（範囲外なら最初 / 最後の要素を使う）
        int index = Mathf.Clamp(currentLap - 1, 0, _waves.Length - 1);
        LapPestWave wave = _waves[index];
        // 配列より先の周回（エンドレスモード）では、_endlessStepLaps 周ごとに 1 体ずつ増やす（上限あり）
        int lapsOver = currentLap - _waves.Length;
        int extra = 0;
        if (lapsOver > 0 && _endlessStepLaps > 0)
        {
            extra = Mathf.Min((lapsOver + _endlessStepLaps - 1) / _endlessStepLaps, _endlessMaxExtra);
        }

        // Random.Range(int, int) は最大値を含まないので +1 する
        int groundCount = Random.Range(wave.groundMin, wave.groundMax + 1) + extra;
        int flyingCount = Random.Range(wave.flyingMin, wave.flyingMax + 1) + extra;
        SpawnPests(_groundPestPrefab, groundCount, _groundY, _groundY);
        SpawnPests(_flyingPestPrefab, flyingCount, _flyingMinY, _flyingMaxY);
        Debug.Log($"[LapPestSpawner] Lap {currentLap}：地上 {groundCount}体 / 飛行 {flyingCount}体 を出現（実際に置けた数 {GetRemainingPestCount()}体）");
    }

    /// <summary>
    /// 指定した Prefab を count 体、間隔をあけてランダムな位置に出す
    /// </summary>
    private void SpawnPests(GameObject prefab, int count, float minY, float maxY)
    {
        if (prefab == null || count <= 0) return;
        float minX = _startX + _safeStartMargin;
        float maxX = _goalX - _safeGoalMargin;
        // この種類ですでに置いた X 座標（間隔のチェックに使う）
        List<float> usedXs = new List<float>();
        for (int i = 0; i < count; i++)
        {
            if (!TryGetSpawnX(minX, maxX, usedXs, out float x))
            {
                // 置き場所が見つからなければ、その種類はここで打ち切る（範囲が狭すぎる / 間隔が広すぎる）
                Debug.LogWarning($"[LapPestSpawner] 置く場所が足りず、{prefab.name} を {i}体で打ち切りました");
                break;
            }

            usedXs.Add(x);
            float y = Random.Range(minY, maxY);
            // 自分の子として作る（シーン遷移の途中で前のシーンに作られて、一緒に消えるのを防ぐ）
            GameObject pest = Instantiate(prefab, new Vector3(x, y, 0f), Quaternion.identity, transform);
            _spawnedPests.Add(pest);
        }
    }

    /// <summary>
    /// ほかの害獣と _minPestSpacing 以上離れた X 座標を探す（見つからなければ false）
    /// </summary>
    private bool TryGetSpawnX(float minX, float maxX, List<float> usedXs, out float result)
    {
        for (int i = 0; i < _maxTryCount; i++)
        {
            float x = Random.Range(minX, maxX);
            bool isFarEnough = true;
            foreach (float other in usedXs)
            {
                if (Mathf.Abs(x - other) < _minPestSpacing)
                {
                    isFarEnough = false;
                    break;
                }
            }

            if (isFarEnough)
            {
                result = x;
                return true;
            }
        }

        result = 0f;
        return false;
    }
}
