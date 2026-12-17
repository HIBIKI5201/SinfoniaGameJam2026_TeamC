using UnityEngine;

/// <summary>
/// カメラをプレイヤーの X 座標になめらかに追いかけさせる（プレイヤーは画面の左寄り、右側を広く見せる）
/// </summary>
public class PlayerCameraFollow : MonoBehaviour
{
    [Tooltip("追いかける対象（プレイヤー）")]
    [SerializeField] private Transform _target;
    [Tooltip("対象からどれだけ右にずらして映すか")]
    [SerializeField] private float _offsetX = 4f;
    [Tooltip("追いかける速さ（大きいほどぴったり付いてくる）")]
    [SerializeField] private float _followSpeed = 8f;

    private void LateUpdate()
    {
        if (_target == null) return;
        float targetX = _target.position.x + _offsetX;
        // 毎フレーム、目標との差を少しずつ縮める（Y と Z はそのまま）
        float t = 1f - Mathf.Exp(-_followSpeed * Time.deltaTime);
        float x = Mathf.Lerp(transform.position.x, targetX, t);
        transform.position = new Vector3(x, transform.position.y, transform.position.z);
    }
}
