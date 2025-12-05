using UnityEngine;
using MySql.Data.MySqlClient;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.SceneManagement;
using System;

public class RankManager : MonoBehaviour
{
    private const string ConnectionString = 
        "Server=localhost;" +         // MySQL 서버 주소 외부서버 사용시 IP값 입력
        "Database=addranking;" +    // 데이터베이스 이름
        "Uid=Basket;" +                 // MySQL 사용자 아이디
        "Pwd=Jung0327!;";             // MySQL 사용자 비밀번호

    // 현재 로그인된 유저의 코드, 이름을 저장함

    public string CurrentLoggedInUser { get; private set; }
    public int CurrentUserId { get; private set; }
    public bool IsLoggedIn => !string.IsNullOrEmpty(CurrentLoggedInUser);

    // 랭킹 정보를 저장할 구조체 (생략)
    public struct RankEntry 
    { 
        public int rank;
        public string userName; 
        public int score;

        public int maxCombo;
    }
    
    // --- 싱글톤 패턴 ---
    public static RankManager Instance;
    void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject); 
            return; 
        }
        Instance = this;
    }
    
    //회원가입 & 로그인

    public void RegisterUser(string userId, string password)
    {
        StartCoroutine(RegisterUserCoroutine(userId, password));
    }

    private IEnumerator RegisterUserCoroutine(string userId, string password)
    {
        // ... (로그 및 쿼리 생략) ...
        string query = 
            $"INSERT INTO user_accounts (user_id, password) VALUES ('{userId}', '{password}');";

        using (MySqlConnection connection = new MySqlConnection(ConnectionString))
        {
            try
            {
                connection.Open();
                MySqlCommand cmd = new MySqlCommand(query, connection);
                cmd.ExecuteNonQuery();
                Debug.Log($"[회원가입] 성공: {userId}");
                
                // 회원가입 성공 메시지를 UIManager로 전달
                UIManager.Instance.UpdateStatusText("회원가입 성공! 로그인해주세요.", true);
            }
            catch (MySqlException ex)
            {
                // ... (에러 처리 및 UIManager 호출) ...
                if (ex.Number == 1062) 
                    UIManager.Instance.UpdateStatusText($"회원가입 실패: 이미 존재하는 닉네임입니다.", false);
                else
                    UIManager.Instance.UpdateStatusText($"DB 오류 발생: {ex.Message}", false);
            }
        }
        yield break;
    }

    public void LoginUser(string userId, string password)
    {
        StartCoroutine(LoginUserCoroutine(userId, password));
    }

    private IEnumerator LoginUserCoroutine(string userId, string password)
    {
        string query = 
            $"SELECT id, user_id FROM user_accounts WHERE user_id='{userId}' AND password='{password}';";
        using (MySqlConnection connection = new MySqlConnection(ConnectionString))
        {
            try
            {
                connection.Open();
                MySqlCommand cmd = new MySqlCommand(query, connection);
                
                using (MySqlDataReader reader = cmd.ExecuteReader())
                {
                   if (reader.Read()) // if (reader.HasRows) 대신 if (reader.Read())로 변경 권장
                    {
                        // reader.Read()를 사용하면 데이터가 로드되므로, 이 블록은 정상 작동합니다.
                        CurrentUserId = reader.GetInt32("id");
                        CurrentLoggedInUser = reader.GetString("user_id"); 

                        Debug.Log($"[로그인] 성공: {CurrentLoggedInUser} (ID: {CurrentUserId})");
                        
                        //  [해결책] 로그인 성공 시점에만 오브젝트를 유지하도록 호출!
                        DontDestroyOnLoad(gameObject);
                        
                        UIManager.Instance.OnLoginSuccess();
                    }
                    else
                    {
                        CurrentLoggedInUser = null;
                        CurrentUserId = 0;
                        UIManager.Instance.UpdateStatusText($"로그인 실패: 닉네임 또는 비밀번호 불일치.", false);
                    }
                }
            }
            catch (MySqlException ex)
            {
                UIManager.Instance.UpdateStatusText($"DB 오류 발생: {ex.Message}", false);
            }
        }
        yield break;
    }

    // =========================================================================
    // B. 랭킹 시스템 로직 (나머지 랭킹, 저장 로직은 유지)
    // =========================================================================
    
    public void SaveMaxScore(int newScore, int maxCombo)
    {
        if (!IsLoggedIn)
        {
            Debug.LogError("[랭킹] 로그인 상태가 아닙니다. 점수 저장을 건너뜁니다.");
            return;
        }
        StartCoroutine(SaveScoreCoroutine(CurrentUserId, newScore, maxCombo));
    }

    private IEnumerator SaveScoreCoroutine(int userId, int newScore ,int maxCombo)
{
    // 1. 기존 점수를 조회하는 쿼리
    string selectQuery = $"SELECT score FROM ranking WHERE user_account_id = {userId};";
    int currentScore = -1; // 초기값 설정

    using (MySqlConnection connection = new MySqlConnection(ConnectionString))
    {
        try
        {
            connection.Open();
            
            // 2. 기존 점수 조회
            MySqlCommand selectCmd = new MySqlCommand(selectQuery, connection);
            object result = selectCmd.ExecuteScalar(); // 단일 값 (score)을 가져옴

            if (result != null)
            {
                // DB에서 가져온 기존 점수를 Int32로 변환
                currentScore = Convert.ToInt32(result); 
            }
            
            // 3. C#에서 점수 비교 (신기록 체크)
            if (newScore > currentScore)
            {
                // 4. 신기록일 경우에만 UPDATE 쿼리 실행
                string updateQuery = 
                    $"INSERT INTO ranking (user_account_id, score, max_Combo) VALUES ({userId}, {newScore}, {maxCombo}) " +
                    $"ON DUPLICATE KEY UPDATE " +
                    $"score = {newScore}, " + 
                    $"max_Combo = GREATEST(max_Combo, {maxCombo});";

                MySqlCommand updateCmd = new MySqlCommand(updateQuery, connection);
                updateCmd.ExecuteNonQuery();
                Debug.Log($"[랭킹] 신기록 저장 성공! {CurrentLoggedInUser}의 새 점수: {newScore}");
            }
            else
            {
                Debug.Log($"[랭킹] 점수 갱신 불필요: {CurrentLoggedInUser}, 기존 점수: {currentScore}, 신규 점수: {newScore}");
            }
        }
        catch (MySqlException ex)
        {
            Debug.LogError($"[랭킹] 점수 저장 중 MySQL 에러: {ex.Message}");
        }
        catch (Exception ex)
        {
            Debug.LogError($"[랭킹] 일반 오류: {ex.Message}");
        }
    }
    yield break;
}
    
    public void LoadRanking()
    {
        StartCoroutine(LoadRankingCoroutine());
    }

    private IEnumerator LoadRankingCoroutine()
    {
        string query = @"
        SELECT u.user_id, r.score, r.max_Combo 
        FROM ranking r
        JOIN user_accounts u ON r.user_account_id = u.id
        ORDER BY r.score DESC 
        LIMIT 10;
        ";
        List<RankEntry> rankingList = new List<RankEntry>();

        using (MySqlConnection connection = new MySqlConnection(ConnectionString))
        {
            try
            {
                connection.Open();
                MySqlCommand cmd = new MySqlCommand(query, connection);
                
                using (MySqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        rankingList.Add(new RankEntry 
                        { 
                            rank = rankingList.Count + 1,
                            userName = reader.GetString("user_id"),
                            score = reader.GetInt32("score"),
                            maxCombo = reader.GetInt32("max_Combo")
                        });
                    }   
                }
                
                // DB 조회 성공 로그는 여기 (B)입니다.
                Debug.Log($"B. DB 조회 완료. {rankingList.Count}개 데이터 수신.");

                DisplayRankingUI(rankingList); 
            }
            catch (MySqlException ex)
            {
                Debug.LogError($"[랭킹] 조회 중 MySQL 에러: {ex.Message}");
            }
        }
        yield break;
    }

    private void DisplayRankingUI(List<RankManager.RankEntry> list)
    {
        RankUIController uiController = FindObjectOfType<RankUIController>();
        
        if (uiController != null)
        {
            Debug.Log("C. RankManager가 RankUIController 호출 성공.");
            uiController.DisplayRanking(list);
        }
        else
        {
            // ... (콘솔 출력 로직 유지) ...
            Debug.Log("--- RankUIController를 찾을 수 없습니다. ---");
            Debug.Log("--- 랭킹 데이터 (테스트 출력) ---");
            foreach (var entry in list)
            {
                Debug.Log($"#{entry.rank}: {entry.userName} ({entry.score:F1}m)");
            }
            Debug.Log("------------------------------------");
        }
    }
}