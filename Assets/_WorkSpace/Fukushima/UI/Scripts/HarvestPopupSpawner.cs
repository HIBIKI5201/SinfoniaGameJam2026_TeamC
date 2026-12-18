using UnityEngine;

/// <summary>
/// 作物を収穫したときに、その場所へ「+500 G」のポップアップを出すクラス
/// ほかのクラスから ShowPopup を呼ぶと、好きな文字・色のポップアップも出せる（「肥料 +1」など）
/// ※Canvas は Screen Space - Overlay を前提にしている
/// </summary>
public class HarvestPopupSpawner : MonoBehaviour
{
    [Tooltip("コピー元にするポップアップ（非表示にしておく）")]
    [SerializeField] private HarvestPopupItem _popupTemplate;
    [Tooltip("ポップアップを置く親（画面全体に広がった RectTransform）")]
    [SerializeField] private RectTransform _popupParent;
    [Tooltip("ワールド座標を画面座標に変えるカメラ（空なら Main Camera を使う）")]
    [SerializeField] private Camera _worldCamera;

    private void OnEnable()
    {
        GameEvents.OnCropHarvested += HandleCropHarvested;
    }

    private void OnDisable()
    {
        GameEvents.OnCropHarvested -= HandleCropHarvested;
    }

    /// <summary>
    /// 収穫されたら、収穫した位置にポップアップを作る
    /// </summary>
    private void HandleCropHarvested(int rewardAmount, Vector3 worldPos)
    {
        HarvestPopupItem popup = CreatePopup(worldPos);
        if (popup == null) return;
        popup.Setup(rewardAmount);
    }

    /// <summary>
    /// 好きな文字・色のポップアップを、ワールド座標の位置に出す
    /// </summary>
    public void ShowPopup(string message, Color color, Vector3 worldPos)
    {
        HarvestPopupItem popup = CreatePopup(worldPos);
        if (popup == null) return;
        popup.SetupText(message, color);
    }

    /// <summary>
    /// ワールド座標の位置に、ポップアップを1つ作って返す（作れないときは null）
    /// </summary>
    private HarvestPopupItem CreatePopup(Vector3 worldPos)
    {
        if (_popupTemplate == null || _popupParent == null)
        {
            return null;
        }

        Camera cam = _worldCamera;
        if (cam == null)
        {
            cam = Camera.main;
        }

        // ワールド座標 → 画面のピクセル座標（カメラが無いときは画面の真ん中）
        Vector3 screenPos = new Vector3(Screen.width * 0.5f, Screen.height * 0.5f, 0f);
        if (cam != null)
        {
            screenPos = cam.WorldToScreenPoint(worldPos);
        }

        HarvestPopupItem popup = Instantiate(_popupTemplate, _popupParent);
        // Overlay の Canvas では、position に画面のピクセル座標をそのまま入れればよい
        popup.transform.position = new Vector3(screenPos.x, screenPos.y, 0f);
        popup.gameObject.SetActive(true);
        return popup;
    }
}
