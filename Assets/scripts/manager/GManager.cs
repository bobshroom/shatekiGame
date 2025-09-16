using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;

public class GManager : MonoBehaviour
{
    public GameObject test;
    public static GManager instance = null;

    // シーン間で共有したい変数を宣言
    // アクセスする際の例：  GManager.instance.totalScore += 10;
    public int totalScore = 0;

    // SampleStage用
    public bool sample_clear = false;
    public int sample_score = 0;

    // Stage1用
    public bool stage1_clear = false;
    public int stage1_score = 0;
    public int shootingScore = 0;
    public int combo = 0;
    public float comboExtraMulti = 1;
    public bool isplay = false;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(this.gameObject);
        }
        else
        {
            Destroy(this.gameObject);
        }
    }
    private void Update()
    {
        if (combo > 4) comboExtraMulti = 1.0f + combo / 250.0f;
        else comboExtraMulti = 1.0f;
    }
    public void result()
    {
        totalScore = stage1_score;
    }


}