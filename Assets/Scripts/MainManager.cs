using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.IO;
using UnityEngine.UIElements; // MIGRATED: New Input System namespace

public class MainManager : MonoBehaviour
{
    public Brick BrickPrefab;
    public int LineCount = 6;
    public Rigidbody Ball;

    public Text BestScoreText;
    public Text ScoreText;
    public GameObject GameOverText;

    public int bestScore = 0;
    public string nickname = "Name";
    public string bestScoreNickname = "Name";

    private bool m_Started = false;
    private int m_Points;

    private bool m_GameOver = false;

    // MIGRATED: InputAction replaces Input.GetKeyDown(KeyCode.Space)
    private InputAction m_LaunchAction;

    public static MainManager Instance;

    // MIGRATED: bind the Space key as a button action
    void Awake()
    {
        LoadBestScore();

        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        m_LaunchAction = new InputAction("Launch", InputActionType.Button, "<Keyboard>/space");
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (scene.name == "game")
        {
            InitializeGame();
        }
    }

    private void InitializeGame()
    {
        BestScoreText = GameObject.Find("BestScore Text").GetComponent<Text>();
        ScoreText = GameObject.Find("Score Text").GetComponent<Text>();
        GameOverText = GameObject.Find("Gameover Text");
        Ball = GameObject.FindWithTag("Ball").GetComponent<Rigidbody>();

        GameObject canvas = GameObject.Find("Canvas");
        GameOverText = canvas.transform.Find("Gameover Text").gameObject;

        LoadBestScore();

        BestScoreText.text = $"Best Score : {bestScoreNickname} : {bestScore}";
        GameOverText.SetActive(false);

        m_Started = false;
        m_GameOver = false;
        m_Points = 0;

        const float step = 0.6f;
        int perLine = Mathf.FloorToInt(4.0f / step);

        int[] pointCountArray = new[] { 1, 1, 2, 2, 5, 5 };
        for (int i = 0; i < LineCount; ++i)
        {
            for (int x = 0; x < perLine; ++x)
            {
                Vector3 position = new Vector3(-1.5f + step * x, 2.5f + i * 0.3f, 0);
                var brick = Instantiate(BrickPrefab, position, Quaternion.identity);
                brick.PointValue = pointCountArray[i];
                brick.onDestroyed.AddListener(AddPoint);
            }
        }
    }
    // MIGRATED: enable the action while the component is active
    void OnEnable()
    {
        if (m_LaunchAction != null)
        {
            m_LaunchAction.Enable();
            SceneManager.sceneLoaded += OnSceneLoaded;
        }
    }

    // MIGRATED: disable the action when the component is inactive
    void OnDisable()
    {
        if (m_LaunchAction != null)
        {
            m_LaunchAction.Disable();
            SceneManager.sceneLoaded -= OnSceneLoaded;
        }
    }

    private void Update()
    {
        if (SceneManager.GetActiveScene().name == "game")
        {
            if (!m_Started)
            {
                if (m_LaunchAction.WasPressedThisFrame()) // MIGRATED: was Input.GetKeyDown(KeyCode.Space)
                {
                    m_Started = true;
                    float randomDirection = Random.Range(-1.0f, 1.0f);
                    Vector3 forceDir = new Vector3(randomDirection, 1, 0);
                    forceDir.Normalize();

                    Ball.transform.SetParent(null);
                    Ball.AddForce(forceDir * 2.0f, ForceMode.VelocityChange);
                }
            }
            else if (m_GameOver)
            {
                if (m_LaunchAction.WasPressedThisFrame()) // MIGRATED: was Input.GetKeyDown(KeyCode.Space)
                {
                    Debug.Log("GameOver");
                    GameOverText.SetActive(false);
                    AddPoint(0);
                    SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
                }
            }
        }
    }

    void AddPoint(int point)
    {
        m_Points += point;
        ScoreText.text = $"Score : {m_Points}";
    }

    public void GameOver()
    {
        m_GameOver = true;
        GameOverText.SetActive(true);
        SaveNewBestScore(m_Points);
    }

    private void SaveNewBestScore(int score)
    {
        if (bestScore < score)
        {
            bestScore = score;
            bestScoreNickname = nickname;

            SaveData data = new SaveData();
            data.bestScore = score;
            data.bestScoreNickname = nickname;

            string json = JsonUtility.ToJson(data);

            File.WriteAllText(Application.persistentDataPath + "/savefile.json", json);
        }
    }

    private void LoadBestScore()
    {
        string path = Application.persistentDataPath + "/savefile.json";

        if (File.Exists(path))
        {
            string json = File.ReadAllText(path);
            SaveData data = JsonUtility.FromJson<SaveData>(json);

            bestScore = data.bestScore;
            bestScoreNickname = data.bestScoreNickname;
        }
    }

    [System.Serializable]
    class SaveData
    {
        public int bestScore;
        public string bestScoreNickname;
    }
}
