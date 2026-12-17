using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

public class StageRandomSpawner : MonoBehaviour
{
    [SerializeField,Header("岩のPrefab")]
    private GameObject _rock;
    [SerializeField,Header("岩の最大個数")]
    private int _maxRockCount;
    [SerializeField,Header("岩の最低個数")]
    private int _minRockCount;
    [SerializeField, Header("SpawnするY座標")]
    private int _y = 0;
    [SerializeField, Header("岩同士の最低距離")]
    private float _minDistance = 1.5f;
    [SerializeField, Header("スタート（リスポン位置）から最初の岩までの空き")]
    private float _startMargin = 3f;
    [SerializeField,Header("ゴール")]
    private Transform _goalPos;
    [SerializeField, Header("1個あたりの最大試行回数")]
    private int _maxTryCount = 30;

    private Vector3 _startPos = new Vector3(0, 0, 0);

    private void Awake()
    {
        SpawnRock();
    }

    void SpawnRock()
    {
        int rockCount = Random.Range(_minRockCount, _maxRockCount + 1);
        float minX = _startPos.x + _startMargin;
        float maxX = _goalPos.position.x - 3;

        var spawnedXPos = new List<float>();

        for (int i = 0; i < rockCount; i++)
        {
            if (!TryGetPosX(minX, maxX, spawnedXPos, out float x))
            {
                Debug.LogWarning($"置く場所が足りず、{i}個で打ち切りました");
                break;
            }

            spawnedXPos.Add(x);
            Instantiate(_rock, new Vector3(x, _y, 0), Quaternion.identity);
        }
    }

    bool TryGetPosX(float minX, float maxX, List<float> spawnedXs, out float result)
    {
        for (int i = 0; i < _maxTryCount; i++)
        {
            float x = Random.Range(minX, maxX);

            bool isCheck = true;
            foreach (float other in spawnedXs)
            {
                if (Mathf.Abs(x - other) < _minDistance)
                {
                    isCheck = false;
                    break;
                }
            }

            if (isCheck)
            {
                result = x;
                return true;
            }
        }

        result = 0;
        return false;
    }
}
