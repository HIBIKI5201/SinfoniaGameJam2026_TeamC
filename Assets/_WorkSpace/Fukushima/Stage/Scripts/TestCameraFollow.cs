using UnityEngine;

/// <summary>
/// テスト用。カメラを対象（プレイヤー）の X 座標に合わせて横に動かすだけの簡単な追従
/// </summary>
public class TestCameraFollow : MonoBehaviour
{
    [Tooltip("追いかける対象（プレイヤー）")]
    [SerializeField] private Transform _target;
    [Tooltip("対象からどれだけ右にずらして映すか（前方を広く見せる）")]
    [SerializeField] private float _offsetX = 5f;

    private void LateUpdate()
    {
        if (_target == null) return;
        // Y と Z はそのままにして、X だけ追いかける
        transform.position = new Vector3(_target.position.x + _offsetX, transform.position.y, transform.position.z);
    }
}
