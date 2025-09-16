using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SoundManager : MonoBehaviour
{
    AudioSource audioSource;
    public static SoundManager Instance;
    public AudioClip scoreUpSE;
    public AudioClip shotSE;
    private float scoreUpSECooldown = 0.05f;
    // Start is called before the first frame update
    void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }

    // Update is called once per frame
    void Update()
    {
        if (scoreUpSECooldown > 0) scoreUpSECooldown -= Time.deltaTime;
    }
    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject); // 重複防止
        }
    }
    public void PlaySE(string seName, Vector3 pos)
    {
        audioSource.pitch = 1f;
        switch (seName)
        {
            case "scoreUp":
                if (scoreUpSECooldown > 0) return;
                audioSource.volume = 0.3f;
                scoreUpSECooldown = 0.05f;
                audioSource.PlayOneShot(scoreUpSE);
                break;
            case "shot":
                audioSource.pitch = Random.Range(0.75f, 1.25f);
                AudioSource.PlayClipAtPoint(shotSE, pos, 1f);
                break;
            default:
                Debug.LogError(seName + "というSEは存在しません");
                break;
        }
    }
}
