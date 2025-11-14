using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class UI : MonoBehaviour
{
    public static UI instance;
    [SerializeField] private TextMeshProUGUI timeText;
    [SerializeField] private TextMeshProUGUI killcountText;
    [SerializeField] private GameObject gameOverUI;
    private int killcount = 0;

    private void Awake()
    {
        instance = this;
        Time.timeScale = 1f;
    }
    private void Update()
    {
        timeText.text = Time.time.ToString("F2") + "s";
    }
    public void EnableGameOverUI()
    {
        Time.timeScale = 0.5f;
        gameOverUI.SetActive(true);
    }
    public void restartLevel()
    {
        int sceneIndex = SceneManager.GetActiveScene().buildIndex;
        SceneManager.LoadScene(sceneIndex);
    }
    public void UpdateKillCount()
    {
        killcount++;
        killcountText.text = "Kills: " + killcount.ToString();
    }
}
