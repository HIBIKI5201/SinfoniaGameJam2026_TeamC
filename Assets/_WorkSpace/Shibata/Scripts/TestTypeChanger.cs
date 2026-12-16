using UnityEngine;
using UnityEngine.InputSystem;

public class TestTypeChanger : MonoBehaviour
{
    [SerializeField]
    private FarmPlot[] _farmPlots;
    [SerializeField]
    private FarmFieldManager _manager;
    private float time = 0;

    private void Update()
    {
        time -= Time.deltaTime;

        if (time > 0.1) return;

        if(Keyboard.current.shiftKey.isPressed)
        {
            time = 1;
            _manager.ResetRandomPlots(3);
        }

        if (Keyboard.current.digit1Key.isPressed)
        {
            time = 1;

            foreach (var f in _farmPlots)
            {
                f.OnHitByBullet(AmmoType.Seed);
            }
        }

        if (Keyboard.current.digit2Key.isPressed)
        {
            time = 1;

            foreach (var f in _farmPlots)
            {
                f.OnHitByBullet(AmmoType.Water);
            }
        }

        if (Keyboard.current.digit3Key.isPressed)
        {
            time = 1;

            foreach (var f in _farmPlots)
            {
                f.OnHitByBullet(AmmoType.Fertilizer);
            }
        }
    }
}
