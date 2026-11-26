using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public enum GameState
{
    Menu,
    Countdown,
    Playing,
    Paused,
    GameOver,
    PowerUpSelection
}

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public GameState CurrentState { get; private set; }

    public static event Action<GameState> OnStateChanged;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    private void Start()
    {
        ChangeState(GameState.Menu);
    }

    private void Update()
    {
        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            HandleEscapeKey();
        }
    }

    private void HandleEscapeKey()
    {
        switch (CurrentState)
        {
            case GameState.Menu:
                QuitGame();
                break;

            case GameState.Playing:
                ChangeState(GameState.Paused);
                break;

            case GameState.Paused:
                QuitGame();
                break;

            case GameState.Countdown:
            case GameState.GameOver:
            case GameState.PowerUpSelection:
                break;
        }
    }

    public void ChangeState(GameState newState)
    {
        CurrentState = newState;

        if (newState == GameState.Paused || newState == GameState.GameOver)
        {
            Time.timeScale = 0f;
        }
        else
        {
            Time.timeScale = 1f;
        }

        OnStateChanged?.Invoke(newState);
    }

    public void StartCountdown() => ChangeState(GameState.Countdown);

    public void StartPlaying() => ChangeState(GameState.Playing);

    public void TriggerGameOver()
    {
        if (CurrentState == GameState.GameOver) return;
        ChangeState(GameState.GameOver);
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void QuitGame() => Application.Quit();
}