using UnityEngine;
using TMPro; // TextMeshPro를 사용하므로 필요
using UnityEngine.SceneManagement; // Time.timeScale 및 향후 씬 로드를 위해 사용

public class ScoreManager : MonoBehaviour
{
    // === 싱글턴 인스턴스 ===
    public static ScoreManager instance;

    // === UI 및 점수 변수 ===
    public int score = 0;
    public TextMeshProUGUI scoreText; // TMPro 네임스페이스가 이미 using에 있으므로 TMPro.TextMeshProUGUI 대신 사용 가능

    // === 승리 조건 변수 ===
    public GameObject victoryPanel; // ✅ 승리 시 활성화할 패널 (인스펙터에서 연결 필요)
    private const int VICTORY_SCORE = 16;
    private bool gameIsOver = false; // ✅ 승리 상태를 추적하는 플래그

    private void Awake()
    {
        // 싱글턴 패턴 구현
        if (instance == null)
        {
            instance = this;
        }
        else if (instance != this)
        {
            Destroy(gameObject);
        }
    }
    
    private void Start()
    {
        // 게임 시작 시 승리 패널 비활성화 확인 (인스펙터 설정이 확실하지 않을 경우 대비)
        if (victoryPanel != null)
        {
            victoryPanel.SetActive(false);
        }
        UpdateScoreText();
    }

    public void AddScore(int amount)
    {
        if (gameIsOver) return; // ✅ 게임이 끝났으면 점수 추가하지 않음

        score += amount;
        
        UpdateScoreText();
        
        CheckVictoryCondition(); // ✅ 점수가 업데이트될 때마다 승리 조건 확인
    }

    private void UpdateScoreText()
    {
        if (scoreText != null)
        {
            // ToString()을 사용하여 문자열 변환
            scoreText.text = "Score: " + score.ToString();
        }
    }
    
    // ✅ 승리 조건 확인 로직
    private void CheckVictoryCondition()
    {
        if (score >= VICTORY_SCORE && !gameIsOver)
        {
            gameIsOver = true; 
            
            // 승리 처리
            Debug.Log("🎉 Victory! Score of " + score + " achieved.");
            
            // 게임 일시 정지 (선택 사항)
            Time.timeScale = 0f; 
            
            // 승리 패널 활성화
            if (victoryPanel != null)
            {
                victoryPanel.SetActive(true);
            }
        }
    }
    
    // ✅ 버튼 클릭 시 호출될 공용 함수 (처음으로 이동하기)
    // 이 함수를 VictoryPanel의 버튼 OnClick 이벤트에 연결해야 합니다.
    public void GoToStartScene()
    {
        Time.timeScale = 1f; // 시간 스케일 복원
        
        // 빌드 설정(Build Settings)에서 가장 첫 번째(0번) 씬을 로드합니다.
        SceneManager.LoadScene(0); 
    }
}