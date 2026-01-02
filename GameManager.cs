using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using System.Collections;

public class GameManager : MonoBehaviour
{
    public TMP_Text enemiesLeftText;
    private int enemiesLeft;
    private bool levelCleared = false;
    public GameObject winPanel;

    void Update()
    {
        if (levelCleared) return;

        enemiesLeft = GameObject.FindGameObjectsWithTag("Enemy").Length;

        if (enemiesLeftText != null)
            enemiesLeftText.text = "Enemies Left: " + enemiesLeft;

        if (enemiesLeft == 0)
        {
            levelCleared = true;
            StartCoroutine(LoadNextLevelAfterDelay());
        }
    }

    IEnumerator LoadNextLevelAfterDelay()
    {
        Debug.Log("Level Cleared!");
        yield return new WaitForSeconds(1.5f);

        if (winPanel != null)
        {
            Time.timeScale = 0f;
            winPanel.SetActive(true);
        }
        else
        {
            Debug.LogWarning("WinPanel not assigned in GameManager!");
        }
    }
}
