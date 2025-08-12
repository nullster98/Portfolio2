using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using Unity.VisualScripting;
using System;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("Player")]
    public GameObject player;
    [SerializeField] private float MaxHP = 10;
    [SerializeField] private float currentHP;
    private SpriteRenderer playerSpriteRenderer;

    [Header("Enemy")]
    public EnemySpawner enemySpawner;
    [SerializeField] public List<GameObject> enemyList = new List<GameObject>();
    public bool isSpawnAble = false;

    [Header("Level")]
    [SerializeField] public int[] levelarray = new int[5];//레벨당 적이 몇마리까지 스폰할것인지

    [Header("UI")]
    [SerializeField] private TMP_Text hpText;
    [SerializeField] private Slider hpSlider;
    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private TMP_Text levelText;
    [SerializeField] private TMP_Text timeText;
    [SerializeField] private TMP_Text resultScoreText;
    [SerializeField] private TMP_Text resultLevelText;
    [SerializeField] private TMP_Text resultTimeText;
    [SerializeField] private GameObject introCanvas;
    [SerializeField] private GameObject mainCanvas;
    [SerializeField] private GameObject resultCanvas;
    [SerializeField] private GameObject nextCanvas;
    [SerializeField] private Button startBtn;
    [SerializeField] private Button endBtn;
    [SerializeField] private Button nextBtn;

    [Header("Audio")]
    [SerializeField] private AudioSource bgm;
    [SerializeField] private AudioSource sfx;
    [SerializeField] private AudioClip[] bgms = new AudioClip[3];
    [SerializeField] private AudioClip[] sfxs = new AudioClip[2];

    [Header("Element")]
    private int level = 0;//0레벨이 1레벨    
    private float time = 0;
    private int score = 0;
    private bool isTimeCheck = false;
    public int count = 0;

    private void Awake()
    {
        Instance = this;
        InitializeGame();
    }

    // Start is called before the first frame update
    void Start()
    {
        currentHP = MaxHP;
        hpSlider.maxValue = MaxHP;
        hpSlider.value = currentHP;
        levelarray = new int[] { 5, 20, 30, 40, 50 };
        UpdateHp();

        if (player != null)//정상적으로 값을 가져오기 위해 체크
        {
            playerSpriteRenderer = player.GetComponent<SpriteRenderer>();
        }



    }

    // Update is called once per frame
    void Update()
    {
        if (isTimeCheck)
        {
            time += Time.deltaTime;
            UpdateTime();
        }
        //Debug.Log(currentHP);
    }

    #region UI
    public void UpdateHp()
    {
        hpText.text = "HP : " + currentHP;
        hpSlider.value = currentHP;
    }

    public void UpdateScore()
    {
        scoreText.text = "Score : " + score;
    }

    void UpdateLevel()
    {
        levelText.text = "Level : " + (level + 1);
    }

    void UpdateTime()
    {
        string min = (Convert.ToInt32(time) / 60 % 60).ToString();
        string sec = (Convert.ToInt32(time) % 60).ToString();

        timeText.text = "Time " + min + " : " + sec;
    }
    #endregion

    #region Damage
    public void Damage(float _damage)
    {
        currentHP -= _damage;
        UpdateHp();
        StopCoroutine(Hit()); // 꼬임없이 새로 시작하게 해주기 위해 ( 연속으로 맞을경우 )
        StartCoroutine(Hit());

        if (currentHP <= 0)
        {
            GameOver();
            Debug.Log("Game Over");
        }
    }

    IEnumerator Hit()
    {

        playerSpriteRenderer.color = Color.red;

        yield return new WaitForSeconds(0.1f);
        playerSpriteRenderer.color = Color.white;
    }

    #endregion

    #region Score
    public int GetScore()
    {

        return score;
    }

    public void SetScore(int _score)
    {
        score += _score;
        UpdateScore();
    }

    #endregion

    #region GameLogic

    void InitializeGame()
    {
        startBtn.onClick.AddListener(GameStart);
        PlayBGM(bgms[0]);
        time = 0;
        isTimeCheck = false;
        enemySpawner.gameObject.SetActive(false);
        nextCanvas.gameObject.SetActive(false);
        introCanvas.SetActive(true);
        mainCanvas.SetActive(false);
        resultCanvas.SetActive(false);
        player.SetActive(false);
    }
    public void GameStart()
    {
        isSpawnAble = true;
        isTimeCheck = true;
        currentHP = MaxHP;
        PlayBGM(bgms[1]);
        nextCanvas.SetActive(false);
        introCanvas.SetActive(false);
        mainCanvas.SetActive(true);
        player.SetActive(true);
        enemySpawner.gameObject.SetActive(true);
        enemyList.Clear();
    }

    public void NextLevel()
    {
        isTimeCheck = false;
        nextBtn.onClick.AddListener(GameStart);
        nextCanvas.SetActive(true);
    }

    public void GameOver()
    {
        isTimeCheck = false;
        endBtn.onClick.AddListener(InitializeGame);
        PlayBGM(bgms[2]);
        resultCanvas.SetActive(true);
        mainCanvas.SetActive(false);
        player.SetActive(false);
        enemySpawner.gameObject.SetActive(false);


        resultScoreText.text = GetScore().ToString();
        resultTimeText.text = GetTime().ToString();
        resultLevelText.text = GetLevel().ToString();
    }
    #endregion

    #region enemylist


    public void AddEnemyList(GameObject _enemy)
    {
        enemyList.Add(_enemy);

        if (enemyList.Count >= levelarray[level])
        {
            isSpawnAble = false;
            StopCoroutine(enemySpawner.SpawnEnemy());
        }


        //if (enemyList.Count < levelarray[level])
        //{
        //    enemyList.Add(_enemy);
        //}
        ////enemyList.Delete
        //else
        //{
        //    isSpawnAble = false;
        //    StopCoroutine(enemySpawner.SpawnEnemy());

        //}
    }

    #endregion

    #region enemydead

    public void StartEnemyDeadCoroutine(Enemy enemy)
    {
        StartCoroutine(EnemyDeadCoroutine(enemy));
    }

    private IEnumerator EnemyDeadCoroutine(Enemy enemy)
    {
        yield return StartCoroutine(enemy.Dead());
    }

    #endregion


    #region Level

    public int GetLevel()
    {
        return level;
    }

    public void SetLevel(int _level) 
    {
        level += _level; 
        UpdateLevel();
    }

    public void LevelUp()
    {
        enemyList.Clear();
        SetLevel(1);
        isSpawnAble = true;

    }

    #endregion

    #region Time

    public float GetTime()
    {
        return time;
    }
    public void SetTime(int _time)
    {
        time = _time;
    }

    #endregion 

    #region Audio
    void PlayBGM(AudioClip audioClip)
    {
        bgm.Stop();
        bgm.clip = audioClip;
        bgm.Play();
    }

    void PlaySFX(AudioClip audioClip)
    {
        sfx.clip = sfxs[0];
        sfx.Play();
    }

    #endregion
}
