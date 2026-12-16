using SymphonyFramework.FermataModule;
using UnityEngine;

public class TestMovingBox : MonoBehaviour, IGameplayPausable
{
    private bool _isPaused = false;

    private void OnEnable() => Fermata.Register(this);
    private void OnDisable() => Fermata.Unregister(this);

    public void Pause() => _isPaused = true;
    public void Resume() => _isPaused = false;

    private void Update()
    {
        if (_isPaused) return;
        transform.Rotate(0f, 0f, 90f * Time.deltaTime); // クルクル回る
    }
}
