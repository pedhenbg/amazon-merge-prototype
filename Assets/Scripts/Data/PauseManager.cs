using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class PauseManager : MonoBehaviour
{
    [SerializeField] private GameObject pausePanel;
    [SerializeField] private Button musicButton;
    [SerializeField] private TextMeshProUGUI musicButtonText;
    [SerializeField] private Button sfxButton;
    [SerializeField] private TextMeshProUGUI sfxButtonText;
    [SerializeField] private float toggleCooldown = 0.25f;

    private float _lastToggleTime;
    private bool _isMusicOn;
    private bool _isSfxOn;

    private void OnEnable()
    {
        GameManager.OnStateChanged += HandleStateChanged;
    }

    private void OnDisable()
    {
        GameManager.OnStateChanged -= HandleStateChanged;
    }

    private void Start()
    {
        if (pausePanel != null) pausePanel.SetActive(false);
        LoadAudioSettings();
        SetupButtons();
    }

    private void HandleStateChanged(GameState state)
    {
        if (pausePanel != null)
        {
            pausePanel.SetActive(state == GameState.Paused);
        }
    }

    private void SetupButtons()
    {
        if (musicButton != null)
        {
            musicButton.onClick.AddListener(ToggleMusic);
        }

        if (sfxButton != null)
        {
            sfxButton.onClick.AddListener(ToggleSFX);
        }
    }

    private void LoadAudioSettings()
    {
        _isMusicOn = PlayerPrefs.GetInt("GameMusic", 1) == 1;
        _isSfxOn = PlayerPrefs.GetInt("GameSFX", 1) == 1;

        ApplyMusicSettings();
        ApplySFXSettings();
    }

    public void TogglePause()
    {
        if (Time.unscaledTime - _lastToggleTime < toggleCooldown) return;
        if (GameManager.Instance == null) return;

        _lastToggleTime = Time.unscaledTime;

        if (GameManager.Instance.CurrentState == GameState.Paused)
        {
            ResumeGame();
        }
        else if (GameManager.Instance.CurrentState == GameState.Playing)
        {
            PauseGame();
        }
    }

    public void PauseGame()
    {
        if (GameManager.Instance != null && GameManager.Instance.CurrentState == GameState.Playing)
        {
            GameManager.Instance.ChangeState(GameState.Paused);
        }
    }

    public void ResumeGame()
    {
        if (GameManager.Instance != null && GameManager.Instance.CurrentState == GameState.Paused)
        {
            GameManager.Instance.ChangeState(GameState.Playing);
        }
    }

    public void RestartGame()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.RestartGame();
        }
        else
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }

    public void QuitToMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(0);
    }

    private void ToggleMusic()
    {
        _isMusicOn = !_isMusicOn;
        ApplyMusicSettings();
    }

    private void ToggleSFX()
    {
        _isSfxOn = !_isSfxOn;
        ApplySFXSettings();
    }

    private void ApplyMusicSettings()
    {
        PlayerPrefs.SetInt("GameMusic", _isMusicOn ? 1 : 0);
        PlayerPrefs.Save();

        if (musicButtonText != null)
        {
            musicButtonText.text = LocalizationManager.Get(_isMusicOn ? "music_on" : "music_off");
        }

        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.SetMusicMute(!_isMusicOn);
        }
    }

    private void ApplySFXSettings()
    {
        PlayerPrefs.SetInt("GameSFX", _isSfxOn ? 1 : 0);
        PlayerPrefs.Save();

        if (sfxButtonText != null)
        {
            sfxButtonText.text = LocalizationManager.Get(_isSfxOn ? "sfx_on" : "sfx_off");
        }

        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.SetSFXMute(!_isSfxOn);
        }
    }
}