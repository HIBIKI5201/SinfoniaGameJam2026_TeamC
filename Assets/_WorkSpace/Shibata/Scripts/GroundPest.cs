using SymphonyFramework.FermataModule;
using UnityEngine;

public class GroundPest : MonoBehaviour, IBulletTarget, IGameplayPausable, IPausable
{
    [SerializeField, Header("移動速度")]
    private float _moveSpeed = 5f;

    public void OnHitByBullet(AmmoType ammoType)
    {
        if(ammoType == AmmoType.Fertilizer)
        {
            Debug.Log("特効ダメージ");
        }

        Destroy(gameObject);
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
}
