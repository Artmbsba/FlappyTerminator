using UnityEngine;

[RequireComponent(typeof(Restarter))]
public class Game : MonoBehaviour
{
    [SerializeField] private Bird _bird;
    [SerializeField] private SpawnerEnemy _spawnerEnemy;
    [SerializeField] private StartScreen _startScreen;
    [SerializeField] private EndGameScreen _endGameScreen;

    private Restarter _restarter;

    private void Awake()
    {
        _restarter = GetComponent<Restarter>();
    }

    private void OnEnable()
    {
        _bird.Died += OnGameOver;
        _spawnerEnemy.Kiiled += OnEnemyKilled;
        _startScreen.PlayButtonClicked += OnPlayButtonClick;
        _endGameScreen.RestartButtonCliced += OnRestartButtonClick;
    }

    private void OnDisable()
    {
        _bird.Died -= OnGameOver;
        _spawnerEnemy.Kiiled -= OnEnemyKilled;
        _startScreen.PlayButtonClicked -= OnPlayButtonClick;
        _endGameScreen.RestartButtonCliced -= OnRestartButtonClick;
    }

    private void Start()
    {
        Time.timeScale = 0f;
        _startScreen.Open();
    }

    private void OnGameOver()
    {
        Time.timeScale = 0;
        _endGameScreen.Open();
    }

    private void StartGame()
    {
        Time.timeScale = 1;
        _restarter.Reset();
    }

    private void OnRestartButtonClick()
    {
        _endGameScreen.Close();
        StartGame();
    }

    private void OnPlayButtonClick()
    {
        _startScreen.Close();
        StartGame();
    }

    private void OnEnemyKilled()
    {
        _bird.SetScore();
    }
}