using SymphonyFramework.FermataModule;
using UnityEngine;

/// <summary>
/// 弾が当たった場所に、多角形の破片をパッと飛び散らせる演出
/// 破片の動き（数・速さ・大きさ・回転）は、同じ GameObject の ParticleSystem の設定で決まる
/// 再生が終わると ParticleSystem の Stop Action（Destroy）で自動で消える
/// </summary>
[RequireComponent(typeof(ParticleSystem))]
public class PolygonImpactEffect : MonoBehaviour, IGameplayPausable
{
    [Tooltip("色の明るい側を、白にどれだけ近づけるか（0 = 弾の色のまま / 1 = 真っ白）")]
    [SerializeField, Range(0f, 1f)] private float _lightenAmount = 0.35f;

    private ParticleSystem _particleSystem;

    private void Awake()
    {
        _particleSystem = GetComponent<ParticleSystem>();
    }

    private void OnEnable()
    {
        Fermata.Register(this);
    }

    private void OnDisable()
    {
        Fermata.Unregister(this);
    }

    /// <summary>
    /// 破片の色を決めて、最初から出し直す（弾の色と、それより少し明るい色の間でばらつく）
    /// </summary>
    public void SetColor(Color color)
    {
        ParticleSystem.MainModule main = _particleSystem.main;
        main.startColor = new ParticleSystem.MinMaxGradient(color, Color.Lerp(color, Color.white, _lightenAmount));
        _particleSystem.Clear();
        _particleSystem.Play();
    }

    public void Pause()
    {
        _particleSystem.Pause();
    }

    public void Resume()
    {
        _particleSystem.Play();
    }
}
