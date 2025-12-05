using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Data; // 데이터베이스 연결 상태(ConnectionState) 등을 사용하기 위해 사용
using MySql.Data.MySqlClient; // MySQL 데이터베이스에 연결하고 명령을 내리기 위한 핵심 라이브러리
using System;
public class DataBaseManager : MonoBehaviour
{
    // instance를 저장하는 static변수 
    // 다른 스크립트에서 DataBaseManager.instance 를 통해 이 스크립트의 public 함수에 접근이 가능
    public static DataBaseManager instance;

    // DB접속 문자열
    private string connectionString;


    // 스크립트의 인스턴스가 생성될때 가장 먼저 호출되는 함수
    // 싱글톤 패턴을 설정하는 역할
    void Awake()
    {
        // instance가 아직 할당되지 않았다면
        if (instance == null)
        {
            // 이 인스턴스를 static 변수인 instance에 할당
            instance = this;
            // 씬이 전환되어도 이 게임 오브젝트가 파괴되지 않도록 설정
            // 모든 씬에서 동일한 DataBaseManager 사용 가능
            DontDestroyOnLoad(gameObject);

            // DB접속 문자열 설정 함수 호출
            CallConnectionString();
        }
        // 만약에 인스턴스가 이미 존재하는데 자기 자신이 아니라면
        else if (instance != this)
        {
            // 새로 생성된 자기 자신을 파괴하여 DataBaseManager가 항상 하나만 존재하도록 설정
            Destroy(gameObject);
        }
    }

    private void CallConnectionString()
    {
        string server = "127.0.0.1";        // 데이터베이스 서버의 IP주소, 로컬 PC에서 테스트할 경우 "127.0.0.1" 또는 "localhost" 를 사용
        string database = "addranking";     // 접속할 데이터베이스의 이름
        string uid = "Basket";            // 데이터베이스에 접속할 사용자 계정 이름
        string password = "Jung0327!";      // 해당 계정의 비밀번호

        // Pooling=true: 커넥션 풀링을 사용하여 매번 연결을 새로 맺는 비용을 없애 성능을 향상
        // 커넥션 풀링 : 미리 일정 수의 데이터베이스 연결을 만들어 풀(pool)에 보관해두고, 필요할 때마다 이 연결을 재사용하는 기법
        // 장점 : 연결 생성/해제 비용 절감, 성능 향상
        // 단점 : 너무 많은 연결이 풀에 쌓여 메모리를 많이 차지할 수 있음, 풀의 최대 커넥션 개수가 제한되어 있어, 요청이 몰릴 경우 풀이 비워질 때까지 대기해야 함
        connectionString = $"SERVER={server};DATABASE={database};UID={uid};PASSWORD={password};PORT=3306;Pooling=true;Max Pool Size=100;";
    }


    public void SaveGameResult(string playername, int score)
    {
        // using : 이 블록을 벗어나면 dbConnection이 자동으로 닫혀서 안정적
        using (MySqlConnection dbConnection = new MySqlConnection(connectionString))
        {
            try
            {
                // 데이터베이스 연결
                dbConnection.Open();

                // MySqlCommand에 SQL 쿼리문 대신 프로시저 이름을 전달
                using (MySqlCommand cmd = new MySqlCommand("InsertPlayerScore", dbConnection))
                {
                    // cmd가 실행할 것이 텍스트 쿼리가 아닌 스토어드 프로시저임을 지정
                    cmd.CommandType = CommandType.StoredProcedure;

                    // 프로시저가 요구하는 파라미터들을 똑같이 추가(이름과 타입이 일치해야 함)
                    cmd.Parameters.AddWithValue("@player_name", playername);
                    cmd.Parameters.AddWithValue("@player_score", score);

                    // 쿼리문이 아닌 프로시저를 실행할 때도 ExecuteNonQuery() 사용
                    cmd.ExecuteNonQuery();
                    Debug.Log($"'{playername}' 님의 점수({score})가 성공적으로 저장되었습니다.");
                }
            }
            catch (Exception e)
            {
                Debug.LogError($"데이터 저장 중 에러 발생: {e.Message}");
            }
        }
    }

/*
    public List<RankEntry> GetRankings()
    {
        List<RankEntry> rankings = new List<RankEntry>();
        using (MySqlConnection dbConnection = new MySqlConnection(connectionString))
        {
            try
            {
                dbConnection.Open();

                // GetPlayerRankings 프로시저의 이름을 전달
                using (MySqlCommand cmd = new MySqlCommand("GetPlayerRankings", dbConnection))
                {
                    // 스토어드 프로시저 지정
                    cmd.CommandType = CommandType.StoredProcedure;

                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        // 읽을 행이 남아있는 동안 반복
                        while (reader.Read())
                        {
                            RankEntry entry = new RankEntry
                            {
                                // 현재 행의 player_name 컬럼에서 값 가져오기
                                playerName = reader.GetString("player_name"),
                                // 현재 행의 player_score 컬럼에서 값 가져오기
                                score = reader.GetInt32("player_score")
                            };
                            rankings.Add(entry);
                        }
                    }
                }
            }
            catch (Exception e)
            {
                Debug.LogError($"랭킹 조회 중 에러 발생: {e.Message}");
            }
        }
        return rankings;
    }
    */
}