using UnityEngine;

/// <summary>
/// カメラの横移動に合わせて、背景の1層をゆっくりずらす（奥ほど遅く、手前ほど速く動いて見える）
/// ※子に同じ絵を3枚（左・真ん中・右）、1枚の幅（_tileWidth）ずつ横に並べておく
/// ※ずらした量が1枚の幅を超えたら位置を戻すので、どこまで走っても背景が途切れない
/// </summary>
[DefaultExecutionOrder(100)]    // カメラが動いたあと（PlayerCameraFollow の LateUpdate のあと）に並べる
public class ParallaxLayer : MonoBehaviour
{
    [Tooltip("追いかけるカメラ（空なら Main Camera）")]
    [SerializeField] private Camera _camera;
    [Tooltip("画面の中で動く速さの割合（0 = 動かない遠くの空 / 1 = 地面と同じ速さ）")]
    [SerializeField, Range(0f, 1f)] private float _parallaxFactor = 0.1f;
    [Tooltip("背景1枚の横幅（ワールド座標。320 ピクセル ÷ 18 = 約 17.78）")]
    [SerializeField] private float _tileWidth = 17.7778f;
    [Tooltip("カメラの高さから、背景の中心をどれだけ上にずらすか")]
    [SerializeField] private float _offsetY = 0f;

    private void LateUpdate()
    {
        if (_camera == null || _camera.gameObject.scene != gameObject.scene)
        {
            _camera = FindSceneCamera();
        }

        if (_camera == null || _tileWidth <= 0f) return;
        Vector3 cameraPos = _camera.transform.position;
        // カメラが進んだ距離 × 割合 = この層が画面の中で左へずれる量
        float shift = cameraPos.x * _parallaxFactor;
        // ずれる量を「-半分の幅 〜 +半分の幅」に収める（1枚ぶんずれたら元の位置に戻ったのと同じに見える）
        float loopShift = Mathf.Repeat(shift + _tileWidth * 0.5f, _tileWidth) - _tileWidth * 0.5f;
        transform.position = new Vector3(cameraPos.x - loopShift, cameraPos.y + _offsetY, transform.position.z);
    }

    /// <summary>
    /// 自分と同じシーンにあるカメラを探す（シーン切替直後に前のシーンのカメラを掴まないため）
    /// </summary>
    private Camera FindSceneCamera()
    {
        foreach (Camera cam in FindObjectsByType<Camera>(FindObjectsSortMode.None))
        {
            if (cam != null && cam.gameObject.scene == gameObject.scene)
            {
                return cam;
            }
        }

        return Camera.main;
    }
}
