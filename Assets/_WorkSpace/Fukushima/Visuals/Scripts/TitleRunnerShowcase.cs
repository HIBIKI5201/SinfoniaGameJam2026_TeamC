using UnityEngine;

/// <summary>
/// タイトル画面の背景演出：育ち切った畑の前を、キャラクターがずっと走り続けて見せるクラス
/// ※物理・当たり判定・入力は付けない（ただカメラを右へ動かして、畑を流しているだけ）
/// ※しくみ：①カメラをゆっくり右へ動かす（ParallaxBackground の ParallaxLayer も、カメラに合わせて自動で動く）
///   ②キャラはカメラの左寄りに付いて来させる（走りアニメだけ再生）
///   ③畑の帯（セグメント）が画面の左へ出たら、右の端へ付け替えて、畑が途切れず続くようにする
/// </summary>
public class TitleRunnerShowcase : MonoBehaviour
{
    [Header("カメラ")]
    [Tooltip("動かすカメラ（空なら Main Camera）")]
    [SerializeField] private Camera _camera;
    [Tooltip("カメラが右へ進む速さ（ワールド座標で1秒あたり）。畑の帯が画面を流れる速さになる")]
    [SerializeField] private float _cameraSpeed = 3f;

    [Header("走るキャラクター")]
    [Tooltip("走って見せるキャラ（見た目だけ。足元が原点）")]
    [SerializeField] private Transform _runner;
    [Tooltip("キャラの体のアニメーター（IsGrounded を ON にして走りループを再生する）")]
    [SerializeField] private Animator _runnerAnimator;
    [Tooltip("カメラの中心から、キャラを横にどれだけずらすか（マイナス = 左。ボタンやロゴに重ならない位置）")]
    [SerializeField] private float _runnerOffsetX = -5.5f;

    [Header("畑の帯（流し続ける部品）")]
    [Tooltip("畑の帯を並べたもの。左端が原点で、右へ _segmentWidth ぶん続く。同じ幅で左から順に並べておく")]
    [SerializeField] private Transform[] _fieldSegments;
    [Tooltip("畑の帯1つの横幅（ワールド座標）")]
    [SerializeField] private float _segmentWidth = 12f;

    private void Awake()
    {
        EnsureSceneCamera();

        if (_runnerAnimator != null)
        {
            // 接地している状態にして、走りのアニメーションをループ再生させる
            _runnerAnimator.SetBool("IsGrounded", true);
        }
    }

    private void LateUpdate()
    {
        EnsureSceneCamera();
        if (_camera == null) return;
        // ParallaxLayer（LateUpdate の実行順 100）より先に動かすので、この LateUpdate は既定の順番のままにする
        Transform cameraTransform = _camera.transform;
        cameraTransform.position += new Vector3(_cameraSpeed * Time.deltaTime, 0f, 0f);
        float cameraX = cameraTransform.position.x;
        // キャラはカメラの左寄りに付いて来る（高さはそのまま）
        if (_runner != null)
        {
            _runner.position = new Vector3(cameraX + _runnerOffsetX, _runner.position.y, _runner.position.z);
        }

        LoopFieldSegments(cameraX);
    }

    /// <summary>
    /// 自分と同じシーンにあるカメラを探す
    /// ※Attacca のシーン切替では新旧シーンが一瞬同時に存在するため、
    /// 　Awake で Camera.main を1回だけ取ると前のシーンのカメラを掴んでしまい、
    /// 　前シーンが消えたあと _camera が null になって動かなくなるのを防ぐ
    /// </summary>
    private void EnsureSceneCamera()
    {
        if (_camera != null && _camera.gameObject.scene == gameObject.scene)
        {
            return;
        }

        _camera = null;
        foreach (Camera cam in FindObjectsByType<Camera>(FindObjectsSortMode.None))
        {
            if (cam != null && cam.gameObject.scene == gameObject.scene)
            {
                _camera = cam;
                return;
            }
        }
    }

    /// <summary>
    /// 画面の左へ完全に出た畑の帯を、並びの右端へ付け替える（帯の数 × 幅だけ右へ動かす）
    /// </summary>
    private void LoopFieldSegments(float cameraX)
    {
        if (_fieldSegments == null) return;
        // 画面の左端（正投影カメラなので、半分の高さ × 縦横比 = 半分の幅）
        float screenLeft = cameraX - _camera.orthographicSize * _camera.aspect;
        float loopLength = _segmentWidth * _fieldSegments.Length;
        foreach (Transform segment in _fieldSegments)
        {
            if (segment == null) continue;
            // 右端が画面の左端より左へ出たら、一周ぶん右へ移す
            if (segment.position.x + _segmentWidth < screenLeft)
            {
                segment.position += new Vector3(loopLength, 0f, 0f);
            }
        }
    }
}
