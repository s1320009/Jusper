using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }
    public bool IsGameOver { get; private set; }

    [Header("スコア")]
    [SerializeField] private int _baseScore = 100;

    [Header("プレイ中のUI")]
    [SerializeField] private GameObject _playPanel;
    [SerializeField] private TextMeshProUGUI _scoreText;
    [SerializeField] private TextMeshProUGUI _comboText;

    [Header("ゲームオーバー時のUI")]
    [SerializeField] private GameObject _gameOverPanel;
    [SerializeField] private TextMeshProUGUI _gameOverText;
    [SerializeField] private TextMeshProUGUI _finalScoreText;
    [SerializeField] private TextMeshProUGUI _finalmaxComboText;

    [Header("スコア別テキスト")]
    [SerializeField] private string _badText = "Oh... nice try!";
    [SerializeField] private string _goodText = "So so!";
    [SerializeField] private string _greatText = "Great!";
    [SerializeField] private string _excellentText = "Excellent!";
    [SerializeField] private string _perfectText = "Congratulations!";
    [SerializeField] private string _legendaryText = "Your highness";

    private int _score;
    private int _maxCombo;
    private int _combo;
    private float _gameOverTimer;

    void Awake()
    {
        Instance = this;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        IsGameOver = false;
        _score = 0;
        _combo = 0;
        _maxCombo = 0;
        if (_playPanel != null) _playPanel.SetActive(true);
        if (_gameOverPanel != null) _gameOverPanel.SetActive(false);
        UpdateUI();
    }

    void Update()
    {
        if (!IsGameOver) return;

        _gameOverTimer += Time.deltaTime;
        if (_gameOverTimer >= 0.5f && Input.GetKeyDown(KeyCode.Space))
        {
            Retry();
        }
    }

    public void OnJust()
    {
        _score += _baseScore * 2;
        _combo++;
        UpdateUI();
    }

    public void OnGood()
    {
        _score += _baseScore;
        ResetCombo();
        UpdateUI();
    }

    public void OnMiss()
    {
        ResetCombo();
        UpdateUI();
    }

    private void ResetCombo()
    {
        if (_combo > _maxCombo)
        {
            _maxCombo = _combo;
        }
        _combo = 0;
    }

    public void Retry()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void GameOver()
    {
        if (IsGameOver) return;
        IsGameOver = true;
        if (_playPanel != null) _playPanel.SetActive(false);
        if (_gameOverPanel != null) _gameOverPanel.SetActive(true);
        if (_finalScoreText != null) _finalScoreText.text = $"SCORE : {_score}";
        if (_finalmaxComboText != null) _finalmaxComboText.text = $"MAX COMBO : {_maxCombo}";
        if (_gameOverText != null)
        {
            if (_score < 2000)
            {
                _gameOverText.text = _badText;
            }
            else if (_score < 4000)
            {
                _gameOverText.text = _goodText;
            }
            else if (_score < 7500)
            {
                _gameOverText.text = _greatText;
            }
            else if (_score < 10000)
            {
                _gameOverText.text = _excellentText;
            }
            else if (_maxCombo >= 30)
            {
                _gameOverText.text = _legendaryText;
            }
            else
            {
                _gameOverText.text = _perfectText;
            }
        }
    }
    private void UpdateUI()
    {
        if (_scoreText != null) _scoreText.text = $"SCORE : {_score}";
        if (_comboText != null) _comboText.text = $"{_combo}";
    }
}
