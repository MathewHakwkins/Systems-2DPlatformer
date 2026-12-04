using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{

    //Public verables
    public static GameManager Instance { get { return _instance; } }
    public int Score = 0;
    public Vector2 SavePoint;
    public PlayerStats Player;


    //Private Verables
    private int SaveScore = 0;
    private static GameManager _instance;
    private Vector2 BaseStart;


    //Public Functions
    public void UpdateSaves(Vector2 CheckpointPosition)
    {
        SavePoint = CheckpointPosition;
        SaveScore = Score;
    }

    public void ResetRespawn()
    {
        SavePoint = BaseStart;
    }
    public void ResetGame()
    {
        SavePoint = BaseStart;
        SaveScore = 0;
        Score = 0;
    }
    public void UpdateScore(int ScoreInput)
    {
        Score += ScoreInput;
    }
    public void LoadLevel(string LevelName)
    {
        SceneManager.LoadScene(LevelName);
    }
    public void StartGame(string StartLevel)
    {
        ResetGame();
        LoadLevel(StartLevel);
    }
    public void Exit()
    {
        Application.Quit();
    }

    public void SetPlayer(PlayerStats PlayerInput)
    {
        Player = PlayerInput;
    }

    //Private functions
    private void Awake()
    {
        CheckisAlone();
        BaseStart = SavePoint;
    }
    private void CheckisAlone()
    {
        //Checks this is the only game manager and sorts it
        if (_instance != null && _instance != this)
            {
                Destroy(gameObject);     
            }
        else
            {
                _instance = this;
                DontDestroyOnLoad(gameObject);
            }
    }


}
