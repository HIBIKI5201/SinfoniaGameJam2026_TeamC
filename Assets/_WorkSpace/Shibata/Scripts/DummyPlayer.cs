using UnityEngine;

public class DummyPlayer : MonoBehaviour, IPlayerDamageable
{
    [SerializeField]
    private float _moveSpeed = 3f;

    private void Update()
    {
        transform.position += Vector3.right * _moveSpeed * Time.deltaTime;
    }

    public void TakeDamage(int amount)
    {
        Debug.Log("ダメージ" + amount + "受けた");
    }
}
