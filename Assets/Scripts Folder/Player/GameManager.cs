using NUnit.Framework;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.AI.Navigation;
using Unity.Netcode;
using UnityEngine;

public enum GameMode
{
    Defence,
    Survival,
    Puzzle
}

public class GameManager : MonoBehaviour
{
    [Header("UI Components")]
    [SerializeField] private TextMeshProUGUI messageText;

    private Coroutine messageCoroutine;

    public GameMode CurrentGameMode;
    // Private static instance to the gameManager
    private static GameManager _gameInstance;
    // Public static property to access the instance
    public static GameManager gameInstance
    {
        get
        {
            if (_gameInstance == null)
            {


            }
            return _gameInstance;
        }
    }
    public NavMeshSurface navMeshSurface;
    public List<GameObject> NodesList = new List<GameObject>();
    public List<GameObject> WeaponsList = new List<GameObject>();
    // Private pause state control variable
    private bool _GameIsPaused;
    // Public property to access the pause state
    public bool gameIsPaused
    {
        get { return _GameIsPaused; }
        private set { _GameIsPaused = value; }
    }

    [SerializeField] NetworkManager network;

    int Score = 0;
    int roundCOunt = 0;


    public void Awake()
    {
        // Ensure that there is only one instance of the GameManager
        if (_gameInstance == null)
        {
            _gameInstance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }

        messageText.gameObject.SetActive(false);
    }

    public void SetGameMode(GameMode mode)
    {
        CurrentGameMode = mode;
    }
    public GameMode GetGameMode()
    {
        return CurrentGameMode;
    }
    public void PauseGame()
    {
        gameIsPaused = true;
        Time.timeScale = 0f; // Pause the game by setting time scale to 0
    }

    public void ResumeGame()
    {
        gameIsPaused = false;
        Time.timeScale = 1f; // Resume the game by setting time scale back to 1
    }

    public void AddScore(int points)
    {
        Score += points;
        Debug.Log("Score: " + Score);
    }

    public int GetScore()
    {
        return Score;
    }

    public int GetRoundCount()
    {
       return roundCOunt;
    }

    public void SetRoundCount(int round)
    {
        roundCOunt = round;
    }

    public void DisplayMessage(string message, float duration = 3f)
    {
        if (messageText == null)
        {
            Debug.LogWarning("Message Text UI reference is missing on GameManager!");
            return;
        }

        // Stop any running message coroutine so messages don't overlap awkwardly
        if (messageCoroutine != null)
        {
            StopCoroutine(messageCoroutine);
        }

        messageCoroutine = StartCoroutine(ShowMessageRoutine(message, duration));
    }

    private IEnumerator ShowMessageRoutine(string message, float duration)
    {
        messageText.text = message;
        messageText.gameObject.SetActive(true);

        // WaitRealtime ensures the timer continues even if the game is paused (Time.timeScale = 0)
        yield return new WaitForSecondsRealtime(duration);

        messageText.text = "";
        messageText.gameObject.SetActive(false);
    }

    public void LoseState()
    {
        DisplayMessage("You Lose! Press R to Restart", 5f);
        PauseGame();
    }

    public void BakeNavSurface()
    {
        if (navMeshSurface != null)
        {
            navMeshSurface.BuildNavMesh();
            Debug.Log("NavMesh baked successfully.");
        }
        else
        {
            Debug.LogWarning("NavMeshSurface reference is missing on GameManager!");
        }
    }
}
