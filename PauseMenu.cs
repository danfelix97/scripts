using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseMenu : MonoBehaviour
{
    public GameObject pausePanel;
    bool isPaused = false;

    void Start()
    {
        pausePanel.SetActive(false);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
            TogglePause();
    }

    public void TogglePause()
    {
        isPaused = !isPaused;
        pausePanel.SetActive(isPaused);
        Time.timeScale = isPaused ? 0 : 1;
    }

    public void RestartGame()
    {
        Time.timeScale = 1;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void QuitGame()
    {
        Time.timeScale = 1;
        Application.Quit();
    }

    public void SaveGame()
    {
        PlayerPrefs.SetInt("SavedLevel", SceneManager.GetActiveScene().buildIndex);
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            PlayerPrefs.SetFloat("PlayerX", player.transform.position.x);
            PlayerPrefs.SetFloat("PlayerY", player.transform.position.y);
        }

        var playerScript = player.GetComponent<PlayerController>();
        if (playerScript != null)
            PlayerPrefs.SetInt("PlayerHealth", playerScript.currentHealth);

        PlayerPrefs.Save();
        Debug.Log("Game Saved!");
    }

    public void LoadGame()
    {
        if (!PlayerPrefs.HasKey("SavedLevel"))
        {
            Debug.LogWarning("No saved game found!");
            return;
        }

        Time.timeScale = 1;

        int level = PlayerPrefs.GetInt("SavedLevel");
        SceneManager.LoadScene(level);

        StartCoroutine(SetPlayerPositionAfterLoad());
    }

    System.Collections.IEnumerator SetPlayerPositionAfterLoad()
    {
        yield return null;
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            float x = PlayerPrefs.GetFloat("PlayerX");
            float y = PlayerPrefs.GetFloat("PlayerY");
            player.transform.position = new Vector3(x, y, 0);

            var playerScript = player.GetComponent<PlayerController>();
            if (playerScript != null)
                playerScript.currentHealth = PlayerPrefs.GetInt("PlayerHealth");
        }
    }
}
