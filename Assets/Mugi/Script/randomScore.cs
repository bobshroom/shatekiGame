using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using unityroom.Api;

public class randomScore : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        GManager.instance.result();
        GetComponent<TextMeshProUGUI>().text = GManager.instance.totalScore.ToString();
        UnityroomApiClient.Instance.SendScore(1, GManager.instance.totalScore, ScoreboardWriteMode.HighScoreDesc);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
