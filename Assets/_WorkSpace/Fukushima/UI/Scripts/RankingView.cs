using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

/// <summary>
/// 通常モード・エンドレスモードをタブ切替で見られるランキングパネル
/// ※このスクリプトは常に表示されているオブジェクトに付け、出し入れするのは _panelRoot だけにする
/// </summary>
public class RankingView : MonoBehaviour
{
    [Header("パネル")]
    [Tooltip("出し入れするランキングパネル本体")]
    [SerializeField] private GameObject _panelRoot;

    [Header("モード切替タブ")]
    [Tooltip("通常モードタブのボタン")]
    [SerializeField] private Button _normalTabButton;
    [Tooltip("エンドレスモードタブのボタン")]
    [SerializeField] private Button _endlessTabButton;
    [Tooltip("通常モードタブの背景 Image")]
    [SerializeField] private Image _normalTabImage;
    [Tooltip("エンドレスモードタブの背景 Image")]
    [SerializeField] private Image _endlessTabImage;
    [Tooltip("通常モードタブの文字")]
    [SerializeField] private TMP_Text _normalTabLabel;
    [Tooltip("エンドレスモードタブの文字")]
    [SerializeField] private TMP_Text _endlessTabLabel;
    [Tooltip("選択中タブのスプライト（空ならスプライトは変えない）")]
    [SerializeField] private Sprite _activeTabSprite;
    [Tooltip("非選択タブのスプライト（空ならスプライトは変えない）")]
    [SerializeField] private Sprite _inactiveTabSprite;
    [Tooltip("選択中タブの文字色")]
    [SerializeField] private Color _activeTabTextColor = Color.white;
    [Tooltip("非選択タブの文字色")]
    [SerializeField] private Color _inactiveTabTextColor = new Color(0.28f, 0.18f, 0.10f);

    [Header("順位行（1位〜5位の順に5つ並べる）")]
    [Tooltip("各行の背景 Image（NEW 強調に使う）")]
    [SerializeField] private Image[] _rowBackgrounds;
    [Tooltip("各行の順位テキスト（1位〜5位）")]
    [SerializeField] private TMP_Text[] _rankTexts;
    [Tooltip("各行のスコアテキスト（出荷額 G）")]
    [SerializeField] private TMP_Text[] _scoreTexts;
    [Tooltip("各行の詳細テキスト（周回数・ランク）")]
    [SerializeField] private TMP_Text[] _detailTexts;
    [Tooltip("各行の NEW! バッジ（今回ランクインした行だけ表示）")]
    [SerializeField] private GameObject[] _newBadges;
    [Tooltip("記録が0件のときに表示するメッセージ")]
    [SerializeField] private TMP_Text _emptyText;

    [Header("行の色")]
    [Tooltip("通常の行の背景色")]
    [SerializeField] private Color _normalRowColor = Color.white;
    [Tooltip("今回ランクインした行の背景色")]
    [SerializeField] private Color _highlightRowColor = new Color(1f, 0.94f, 0.68f);

    [Header("とじるボタン")]
    [Tooltip("パネルをとじるボタン（右上の X と下の「とじる」）")]
    [SerializeField] private Button[] _closeButtons;

    /// <summary>いま表示しているタブ（false = 通常 / true = エンドレス）</summary>
    private bool _showingEndless = false;
    /// <summary>今回ランクインしたモード</summary>
    private bool _highlightIsEndless = false;
    /// <summary>今回ランクインした順位インデックス（0〜4。強調なしは -1）</summary>
    private int _highlightIndex = -1;
    /// <summary>クリック音を鳴らす GameAudioController（同じシーンから自動取得）</summary>
    private GameAudioController _audio;

    private void Awake()
    {
        if (_normalTabButton != null)
        {
            _normalTabButton.onClick.AddListener(OnClickNormalTab);
        }

        if (_endlessTabButton != null)
        {
            _endlessTabButton.onClick.AddListener(OnClickEndlessTab);
        }

        if (_closeButtons != null)
        {
            for (int i = 0; i < _closeButtons.Length; i++)
            {
                if (_closeButtons[i] != null)
                {
                    _closeButtons[i].onClick.AddListener(OnClickClose);
                }
            }
        }

        Close();
    }

    private void Update()
    {
        if (_panelRoot == null || !_panelRoot.activeSelf) return;
        if (Keyboard.current == null) return;
        if (Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            OnClickClose();
        }
    }

    /// <summary>
    /// ランキングパネルを開く（initialEndless = 最初に開くタブ、highlightIndex = 今回ランクインした順位）
    /// </summary>
    public void Open(bool initialEndless = false, int highlightIndex = -1)
    {
        _showingEndless = initialEndless;
        _highlightIsEndless = initialEndless;
        _highlightIndex = highlightIndex;
        RefreshView();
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

    /// <summary>
    /// 現在のタブに合わせてタブ見た目と上位5件のリストを更新する
    /// </summary>
    public void RefreshView()
    {
        UpdateTabVisuals();
        List<RankingEntry> entries = RankingStorage.Load(_showingEndless);
        if (_emptyText != null)
        {
            _emptyText.gameObject.SetActive(entries.Count == 0);
        }

        int rowCount = _scoreTexts != null ? _scoreTexts.Length : 0;
        for (int i = 0; i < rowCount; i++)
        {
            bool hasEntry = i < entries.Count;
            bool isNew = hasEntry && _highlightIndex == i && _showingEndless == _highlightIsEndless;

            if (_rankTexts != null && i < _rankTexts.Length && _rankTexts[i] != null)
            {
                _rankTexts[i].text = $"{i + 1}位";
            }

            if (_scoreTexts[i] != null)
            {
                _scoreTexts[i].text = hasEntry ? UiText.Gold(entries[i].score) : "---";
            }

            if (_detailTexts != null && i < _detailTexts.Length && _detailTexts[i] != null)
            {
                if (!hasEntry)
                {
                    _detailTexts[i].text = "";
                }
                else if (_showingEndless)
                {
                    _detailTexts[i].text = $"{entries[i].lap}周  ランク {entries[i].rankLetter}";
                }
                else
                {
                    string status = entries[i].isCleared ? "クリア" : $"{entries[i].lap}周";
                    _detailTexts[i].text = $"{status}  ランク {entries[i].rankLetter}";
                }
            }

            if (_newBadges != null && i < _newBadges.Length && _newBadges[i] != null)
            {
                _newBadges[i].SetActive(isNew);
            }

            if (_rowBackgrounds != null && i < _rowBackgrounds.Length && _rowBackgrounds[i] != null)
            {
                _rowBackgrounds[i].color = isNew ? _highlightRowColor : _normalRowColor;
            }
        }
    }

    private void OnClickNormalTab()
    {
        if (!_showingEndless) return;
        PlayClickSe();
        _showingEndless = false;
        RefreshView();
    }

    private void OnClickEndlessTab()
    {
        if (_showingEndless) return;
        PlayClickSe();
        _showingEndless = true;
        RefreshView();
    }

    private void OnClickClose()
    {
        PlayClickSe();
        Close();
    }

    private void UpdateTabVisuals()
    {
        ApplyTabStyle(_normalTabImage, _normalTabLabel, !_showingEndless);
        ApplyTabStyle(_endlessTabImage, _endlessTabLabel, _showingEndless);
    }

    private void ApplyTabStyle(Image tabImage, TMP_Text tabLabel, bool isActive)
    {
        if (tabImage != null)
        {
            Sprite targetSprite = isActive ? _activeTabSprite : _inactiveTabSprite;
            if (targetSprite != null)
            {
                tabImage.sprite = targetSprite;
            }

            tabImage.color = isActive ? Color.white : new Color(0.88f, 0.85f, 0.80f);
        }

        if (tabLabel != null)
        {
            tabLabel.color = isActive ? _activeTabTextColor : _inactiveTabTextColor;
        }
    }

    private void PlayClickSe()
    {
        if (_audio == null || _audio.gameObject.scene != gameObject.scene)
        {
            _audio = null;
            foreach (GameAudioController candidate in FindObjectsByType<GameAudioController>(FindObjectsSortMode.None))
            {
                if (candidate != null && candidate.gameObject.scene == gameObject.scene)
                {
                    _audio = candidate;
                    break;
                }
            }
        }

        if (_audio != null)
        {
            _audio.PlayUiClick();
        }
    }
}
