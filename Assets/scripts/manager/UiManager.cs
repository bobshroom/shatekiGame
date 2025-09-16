using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class UiManager : MonoBehaviour
{
    public TMP_Text scoreText;
    public TMP_Text comboText;
    public TMP_Text timeLeftText;
    public TMP_Text fpsText;
    public float fpsUpdateInterval = 0.5f;
    // Start is called before the first frame update
    void Start()
    {

    }
    void Update()
    {
        fpsUpdateInterval -= Time.deltaTime;
        if (fpsUpdateInterval < 0.0f)
        {
            updateFpsText();
            fpsUpdateInterval = 0.5f;
        }
    }
    // Update is called once per frame
    void FixedUpdate()
    {
        UpdateScoreText(GManager.instance.shootingScore);
        UpdateComboText(GManager.instance.combo);
        UpdateTimeLeftText(bobTimeManager.timeLeft);
    }
    void UpdateScoreText(int score)
    {
        if (int.Parse(scoreText.text) < score)
        {
            int updateScore;
            if (Time.deltaTime < 0.01f)
            {
                updateScore = (score - int.Parse(scoreText.text)) / 100; //処理落ちしているときにスコアが一気に上がるのを防ぐ
            }
            else
            {
                updateScore = (score - int.Parse(scoreText.text)) / 5; //処理落ちしているときにスコアが一気に上がるのを防ぐ
            }
            scoreText.text = (int.Parse(scoreText.text) + updateScore + 1).ToString();
            SoundManager.Instance.PlaySE("scoreUp", new Vector2(0, 0));
        }
        else if (int.Parse(scoreText.text) > score) scoreText.text = (int.Parse(scoreText.text) - 1).ToString();
    }
    void UpdateComboText(int combo)
    {
        if (combo > 4) comboText.text = combo.ToString() + "COMBO!";
        else comboText.text = "";
    }
    void UpdateTimeLeftText(float timeLeft)
    {
        timeLeftText.text = timeLeft.ToString("F2");
    }
    void updateFpsText()
    {
        fpsText.text = (1.0f / Time.deltaTime).ToString("F1") + "FPS";
    }
}
