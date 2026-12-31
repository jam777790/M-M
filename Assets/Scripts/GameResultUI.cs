using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class GameResultUI : MonoBehaviour
{
    public static GameResultUI Instance { get; private set; }

    [Header("루트 패널")]
    public GameObject resultPanel;

    [Header("결과 타이틀 스프라이트")]
    public Image titleImage;
    public Sprite deadSprite;
    public Sprite survivedSprite;

    [Header("결과 텍스트")]
    public TextMeshProUGUI textSurvivalTime;
    public TextMeshProUGUI textKillCount;
    public TextMeshProUGUI textMaxLevel;

    [Header("버튼")]
    public Button btnRestart;
    public Button btnTitle;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);

        if (resultPanel != null)
        {
            resultPanel.SetActive(false);
        }

        if (btnRestart != null)
            btnRestart.onClick.AddListener(OnClickRestart);

        if (btnTitle != null)
            btnTitle.onClick.AddListener(OnClickTitle);
    }

    public void OpenResultPopup(bool isClear)
    {
        resultPanel.SetActive(true);
        Time.timeScale = 0f;

        AudioManager.Instance?.StopBgm();
        AudioManager.Instance?.PlaySfx(isClear ? SfxType.Win : SfxType.Lose);

        if (InGameHUD.Instance != null)
        {
            InGameHUD.Instance.StopTimer();

            float totalSec = InGameHUD.Instance.GetElapsedTime();
            int minutes = Mathf.FloorToInt(totalSec / 60F);
            int seconds = Mathf.FloorToInt(totalSec % 60F);
            textSurvivalTime.text = string.Format("생존 시간 : {0:00}:{1:00}", minutes, seconds);

            textKillCount.text = $"처치한 적 : {InGameHUD.Instance.GetKillCount()}";
        }

        if (LevelManager.Instance != null)
        {
            textMaxLevel.text = $"도달 레벨 : Lv. {LevelManager.Instance.currentLevel}";
        }

        if (titleImage != null)
        {
            titleImage.sprite = isClear ? survivedSprite : deadSprite;
        }
    }

    public void OnClickRestart()
    {
        AudioManager.Instance?.PlaySfx(SfxType.Select);
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void OnClickTitle()
    {
        AudioManager.Instance?.PlaySfx(SfxType.Select);
        Time.timeScale = 1f;
        SceneManager.LoadScene("TitleScene");
    }
}
