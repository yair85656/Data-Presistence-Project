using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Random = UnityEngine.Random;

public class MainManager : MonoBehaviour
{
    public Brick BrickPrefab;
    public int LineCount = 6;
    public Rigidbody Ball;

    public Text ScoreText;
    public Text HighScoreText;
    public TextMeshProUGUI NameText;
    public GameObject GameOverText;
    
    private bool m_Started = false;
    private int m_Points;
    private int m_HighScore;
    
    private bool m_GameOver = false;

    
    // Start is called before the first frame update
    void Start()
    {
        const float step = 0.6f;
        int perLine = Mathf.FloorToInt(4.0f / step);
        
        int[] pointCountArray = new [] {1,1,2,2,5,5};
        for (int i = 0; i < LineCount; ++i)
        {
            for (int x = 0; x < perLine; ++x)
            {
                Vector3 position = new Vector3(-1.5f + step * x, 2.5f + i * 0.3f, 0);
                var brick = Instantiate(BrickPrefab, position, Quaternion.identity);
                brick.PointValue = pointCountArray[i];
                brick.onDestroyed.AddListener(AddPoint);
            }
        }
        MainSave.Instance.LoadPlayer();
    }
    
    private void Update()
    {
        NameText.text = MainSave.Instance.name;
        m_HighScore = MainSave.Instance.Score;
        HighScoreText.text = " High score : " + MainSave.Instance.Score + " Score holder: " + MainSave.Instance.m_name;
        if (!m_Started)
        {
            if (Input.GetKeyDown(KeyCode.Space))
            {

                m_Started = true;
                float randomDirection = Random.Range(-1.0f, 1.0f);
                Vector3 forceDir = new Vector3(randomDirection, 1, 0);
                forceDir.Normalize();

                Ball.transform.SetParent(null);
                Ball.AddForce(forceDir * 2.0f, ForceMode.VelocityChange);
            }
        }
        else if (m_GameOver)
        {
            if (m_Points > m_HighScore)
            {
                m_HighScore = m_Points;
                MainSave.Instance.m_name = MainSave.Instance.name;
                MainSave.Instance.Score = m_HighScore;
                MainSave.Instance.SavePlayer();
            }
            HighScoreText.text = "High score : " + m_HighScore + "Score holder" + MainSave.Instance.m_name;
            if (Input.GetKeyDown(KeyCode.Space))
            {
                SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
            }
        }
    }

    void AddPoint(int point)
    {
        m_Points += point;
        ScoreText.text = $"Score : {m_Points}";
    }

    public void GameOver()
    {
        m_GameOver = true;
        GameOverText.SetActive(true);

        
    }

    public void MainToMenu()
    {
        Application.LoadLevel(0);
    }
}
