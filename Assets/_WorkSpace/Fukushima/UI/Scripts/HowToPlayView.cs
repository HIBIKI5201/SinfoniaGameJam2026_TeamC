using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// タイトル画面の「あそびかた」パネル（開く・とじる。Esc キーでもとじる）
/// ※このスクリプトは常に表示されているオブジェクトに付け、出し入れするのは _panelRoot だけにする
/// </summary>
public class HowToPlayView : MonoBehaviour
{
    [Header("パネル")]
    [Tooltip("出し入れする「あそびかた」パネル本体")]
    [SerializeField] private GameObject _panelRoot;

    [Header("ボタン")]
    [Tooltip("パネルをとじるボタン（右上の X と、下の「とじる」）")]
    [SerializeField] private UnityEngine.UI.Button[] _closeButtons;

    private void Awake()
    {
        for (int i = 0; i < _closeButtons.Length; i++)
        {
            if (_closeButtons[i] != null)
            {
                _closeButtons[i].onClick.AddListener(Close);
            }
        }

        // 最初はとじておく
        Close();
    }

    private void Update()
    {
        if (_panelRoot == null || !_panelRoot.activeSelf)
        {
            return;
        }

        // キーボードがつながっていないときは何もしない
        if (Keyboard.current == null)
        {
            return;
        }

        if (Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            Close();
        }
    }

    /// <summary>
    /// パネルを開く
    /// </summary>
    public void Open()
    {
        if (_panelRoot != null)
        {
            _panelRoot.SetActive(true);
        }
    }

    /// <summary>
    /// パネルをとじる
    /// </summary>
    public void Close()
    {
        if (_panelRoot != null)
        {
            _panelRoot.SetActive(false);
        }
    }
}
