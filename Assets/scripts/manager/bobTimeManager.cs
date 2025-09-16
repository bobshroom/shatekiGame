using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class bobTimeManager : MonoBehaviour
{
    [SerializeField] private float timeLeftPrivate;
    public static float timeLeft;
    [SerializeField] private GameObject endscreen;
    public static float waitTime = 3.0f;
    // Start is called before the first frame update
    void Start()
    {
        timeLeft = timeLeftPrivate;

    }

    // Update is called once per frame
    void FixedUpdate()
    {
        waitTime -= Time.deltaTime;
        if (waitTime < 0.0f) GManager.instance.isplay = true;
        if (GManager.instance.isplay && timeLeft > 0.0f) timeLeft -= Time.deltaTime;
        if (timeLeft < 0.0f)
        {
            GetComponent<AudioSource>().Play();
            timeLeft = 0.0f;
            GManager.instance.isplay = false;
            endscreen.SetActive(true);

            StartCoroutine(FinishAndTransition());
        }
    }

    private IEnumerator FinishAndTransition()
    {
        yield return new WaitForSeconds(3.0f); // 2秒待つ

        GManager.instance.stage1_score = GManager.instance.shootingScore;

        // シーン名を指定して遷移
        SceneManager.LoadScene("ResultScene");
    }
}
