using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class GameResultUI : MonoBehaviour
{
    public static GameResultUI Instance { get; private set; }

    [Header("루트 패널")]
    public GameObject resultPanel; // Popup_Result 오브젝트

    [Header("결과 타이틀 스프라이트")]
    public Image titleImage;
    public Sprite deadSprite;      // 시트의 DEAD... 스프라이트
    public Sprite survivedSprite;  // 시트의 SURVIVED! 스프라이트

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

    /// <summary>
    /// 게임 결과창 노출 진입점
    /// </summary>
    /// <param name="isClear">true면 승리(SURVIVED!), false면 패배(DEAD...)</param>
    public void OpenResultPopup(bool isClear)
    {
        resultPanel.SetActive(true);

        // 1. 게임 루프 완전 일시정지
        Time.timeScale = 0f;

        // 2. HUD 타이머 정지 및 수치 가져오기
        if (InGameHUD.Instance != null)
        {
            InGameHUD.Instance.StopTimer();

            float totalSec = InGameHUD.Instance.GetElapsedTime();
            int minutes = Mathf.FloorToInt(totalSec / 60F);
            int seconds = Mathf.FloorToInt(totalSec % 60F);
            textSurvivalTime.text = string.Format("생존 시간 : {0:00}:{1:00}", minutes, seconds);

            textKillCount.text = $"처치한 적 : {InGameHUD.Instance.GetKillCount()}";
        }

        // 3. 도달 레벨 표시
        if (LevelManager.Instance != null)
        {
            textMaxLevel.text = $"도달 레벨 : Lv. {LevelManager.Instance.currentLevel}";
        }

        // 4. 승리/패배 스프라이트 분기
        if (titleImage != null)
        {
            titleImage.sprite = isClear ? survivedSprite : deadSprite;
        }
    }

    public void OnClickRestart()
    {
        // 씬 재시작 전 반드시 timeScale을 1로 복구해야 게임이 멈추지 않음
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void OnClickTitle()
    {
        Time.timeScale = 1f;
        // 빌드 세팅에 등록된 TitleScene 또는 0번 씬 로드
        SceneManager.LoadScene("TitleScene");
    }
}
