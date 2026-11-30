using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [SerializeField] List<LevelDataSO> _levels = new List<LevelDataSO>();
    int _curLevel = 0;
    int _curScene = 1;

    public static event Action<bool> GameOver;

    void Awake()
    {
        if (Instance != null)
        {
            if (Instance != this) Destroy(this);
        }
        else
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
    }

    public void StartGame()
    {
        _curLevel = 0;
        _curScene = 1;
        LoadLevel();
        Time.timeScale = 1;
        enemyManager.Instance._spawning = true;
    }

    public void LoadLevel()
    {
        if (_curLevel >= _levels.Count)
        {
            GameWon();
            return;
        }

        //change scenes
        if (_levels[_curLevel]._scene != _curScene)
        {
            _curScene = _levels[_curLevel]._scene;
            SceneManager.LoadScene(_curScene);
            PlayerController.Instance.UpdateLevel(_curScene - 1);
        }
        enemyManager.Instance.LoadLevel(_levels[_curLevel]._enemySpawns);
        if (PlayerController.Instance != null) PlayerController.Instance.StartUpgrade();
        _curLevel++;
    }

    public void GameLoss()
    {
        GameOver?.Invoke(false);
        Time.timeScale = 0;
    }

    public void GameWon()
    {
        GameOver?.Invoke(true);
        Time.timeScale = 0;
    }
}