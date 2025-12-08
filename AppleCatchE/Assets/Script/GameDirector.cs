using UnityEngine;
using TMPro;
using UnityEngine.UI;
using Mono.Cecil.Cil;
using UnityEngine.SceneManagement;
public class GameDirector : MonoBehaviour
{

    
    GameObject generator;


    GameObject timerText;
    Scrollbar comboTimerBar;


    GameObject pointText;
    GameObject comboText;
    GameObject multicomboText;
    GameObject highScore;


    GameObject gameoverText;
    GameObject gameOverButton;


    public int appleLevel = 0;
    float time = 60.0f;
    int point = 0;
    

    public int combo = 0;

    int maxCombo = 0;
    float comboTimer = 0f;

    float slowTime = 0f;
    float originalTimeScale = 1f;

    public int multiPoint = 1;

    float comboTimerMax = 3.0f;

    int highScoreValue = 0; 

    public bool isGameOver = false;


    void Start()
    {
        Time.timeScale = originalTimeScale;
        this.timerText = GameObject.Find("Time");
        this.pointText = GameObject.Find("Point");
        this.generator = GameObject.Find("ItemGenerator");
        this.comboText = GameObject.Find("Combo");
        this.comboTimerBar = GameObject.Find("ComboTimerUi").GetComponent<Scrollbar>();
        this.multicomboText = GameObject.Find("MultiComboStack");
        this.gameoverText = GameObject.Find("GameOverText");
        gameoverText.SetActive(false); 
        this.highScore = GameObject.Find("HighScore");
        highScore.SetActive(false);
        this.gameOverButton = GameObject.Find("GameOverButton");
        gameOverButton.SetActive(false); 
    }

    void Update()
    {
        if (highScoreValue < point)
        {
            highScoreValue = point; 
        }
        if (combo > maxCombo)
        {
            maxCombo = combo; 
        }


        this.time -= Time.deltaTime;

        if (combo > 0)
        {
            comboTimer -= Time.deltaTime;
            if (comboTimer <= 0)
            {
                combo = 0;
            }
        }
        
        if (combo >= 45)
        {
            multiPoint = 3; 
        }
        else if (combo >= 25)
        {
            multiPoint = 2; 
        }
        else
        {
            multiPoint = 1; 
        }




        #region OnDeath
if (this.time < 0 && !isGameOver) // isGameOver가 false일 때만 실행
{
    this.time = 0;
    this.generator.GetComponent<ItemGenerator>().SetParameter(10000.0f, 0);
    this.highScore.GetComponent<TextMeshProUGUI>().text = "Your High Score : " + highScoreValue.ToString(); 
    gameoverText.SetActive(true); 
    highScore.SetActive(true); 
    gameOverButton.SetActive(true); 
    
    // 점수 저장 로직은 단 한 번만 호출
    RankManager.Instance.SaveMaxScore(highScoreValue, maxCombo);
    
    // 실행 후 플래그를 true로 변경하여 재실행 방지
    isGameOver = true; 
    //Debug.Log("죽었으니 움직여선 안된다");
    
}
#endregion


        else if (appleLevel <= 10)
        {
            this.generator.GetComponent<ItemGenerator>().SetParameter(0.7f, -2f);
        }
        else if (appleLevel <= 20)
        {
            this.generator.GetComponent<ItemGenerator>().SetParameter(0.5f, -3f);
        }
        else if (appleLevel <= 35)
        {
            this.generator.GetComponent<ItemGenerator>().SetParameter(0.4f, -4f);
        }
        else 
        {
            this.generator.GetComponent<ItemGenerator>().SetParameter(0.3f, -5f);
        }

        this.timerText.GetComponent<TextMeshProUGUI>().text = this.time.ToString("F1");
        this.pointText.GetComponent<TextMeshProUGUI>().text = this.point.ToString() + " point";

        this.comboText.GetComponent<TextMeshProUGUI>().text = "Combo = " +this.combo.ToString();
        this.multicomboText.GetComponent<TextMeshProUGUI>().text = this.multiPoint.ToString() + "X ";

        if (slowTime > 0)
        {
            slowTime -= Time.deltaTime;
            Time.timeScale = 0.5f; 
        }
        else if (!isGameOver)
        {
            Time.timeScale = originalTimeScale;
        }
        else
        {
            Time.timeScale = 0f;
        }



        if (comboTimerBar != null)
        {
            comboTimerBar.size = Mathf.Clamp01(comboTimer / comboTimerMax);
        }

    }
    
    public void GetClock()
    {
        slowTime = 1.5f; 
    }


   
    public void GetApple()
    {
        appleLevel++;
        this.point += 100;
        combo++;
        comboTimer = 3.0f; 
        comboTimerMax = 3.0f;
        if (combo > 1)
        {
            this.point += (combo * 10) * multiPoint; 
        }
        if (combo >= 7)
        {
            this.time += 3.0f;
        }
    }

    
   
    public void GetBomb()
    {
        this.point /= 2;
        combo = 0; 
        time -= 10.0f; 
    }

    public void GetGoldenApple()
    {
        appleLevel++;
        this.point += 500; 
                          
        combo++;
        comboTimer = 3.0f; 
        comboTimerMax = 3.0f;
        if (combo > 1)
        {
            this.point += (combo * 10) * multiPoint;
        }
        if (combo >= 7)
        {
            this.time += 5.0f;
        }
    }
    /*
    void GoToTitle()
    {
        LevelManager lm = FindObjectOfType<LevelManager>();
        if (lm != null)
        {
            lm.LoadTitleScene();
        }
    }*/

}
