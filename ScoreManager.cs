using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager Instance;

    public int CurrentScore { get; private set; } = 0;

    [Header("Optional: auto-hook UI by tag")]
    [SerializeField] TMP_Text scoreText; 

    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    void OnDestroy() => SceneManager.sceneLoaded -= OnSceneLoaded;

    void OnSceneLoaded(Scene s, LoadSceneMode m)
    {
        if (!scoreText)
        {
            var go = GameObject.FindGameObjectWithTag("ScoreText");
            if (go) scoreText = go.GetComponent<TMP_Text>();
        }
        RefreshUI();
    }

    public void Add(int amount)
    {
        CurrentScore += amount;
        RefreshUI();
        Debug.Log($"Score +{amount} → {CurrentScore}");
    }

    public void ResetScore()
    {
        CurrentScore = 0;
        RefreshUI();
    }

    void RefreshUI()
    {
        if (scoreText) scoreText.text = $"Score: {CurrentScore}";
    }
}
