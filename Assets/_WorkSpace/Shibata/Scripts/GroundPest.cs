using SymphonyFramework.FermataModule;
using UnityEngine;

public class GroundPest : MonoBehaviour, IBulletTarget, IGameplayPausable, IPausable
{
    [SerializeField, Header("移動速度")]
    private float _moveSpeed = 5f;
    private Rigidbody2D _rb;
    private bool _isPaused;
    private Vector2 _savedVel;

    void OnEnable() => Fermata.Register(this);
    void OnDisable() => Fermata.Unregister(this);
    void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
    }
    public void Pause()
    {
        _isPaused = true;
        _savedVel = _rb.linearVelocity;
        _rb.simulated = false;
    }

    public void OnHitByBullet(AmmoType ammoType)
    {
        if (ammoType == AmmoType.Fertilizer)
        {
            Debug.Log("特効ダメージ");
        }

        Destroy(gameObject);
    }

    public void Resume() 
    {
        _isPaused = false; 
        _rb.simulated = true; 
        _rb.linearVelocity = _savedVel; 
    }

    private void Update()
    {
        if (_isPaused) return;
        transform.position += Vector3.left * _moveSpeed * Time.deltaTime;
    }
}
