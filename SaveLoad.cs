using UnityEngine;
using UnityEngine.SceneManagement;

public class SaveSystem : MonoBehaviour
{
    public void SaveProgress()
    {
        PlayerPrefs.SetInt("Level", SceneManager.GetActiveScene().buildIndex);
        PlayerPrefs.Save();
    }

    public void LoadProgress()
    {
        int level = PlayerPrefs.GetInt("Level", 0);
        SceneManager.LoadScene(level);
    }
}
