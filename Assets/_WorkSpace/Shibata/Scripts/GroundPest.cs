using SymphonyFramework.FermataModule;
using UnityEngine;

public class GroundPest : MonoBehaviour, IBulletTarget, IGameplayPausable, IPausable
{
    [SerializeField, Header("移動速度")]
    private float _moveSpeed = 5f;

    public void OnHitByBullet(AmmoType ammoType)
    {

    }

    public void Pause()
    {

    }

    public void Resume()
    {

    }

    private void Update()
    {
        transform.position += Vector3.left * _moveSpeed * Time.deltaTime;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
    }
}
