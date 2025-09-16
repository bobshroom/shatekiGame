using System.Collections;
using System.Collections.Generic;
using System.Data.Common;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SocialPlatforms.Impl;

public class bobTargetController : MonoBehaviour
{
    public bool alive = true;
    [SerializeField] private int score;
    public bool bat;
    public float angryTime;
    public int id;
    public float aliveTime;
    [SerializeField] private AudioClip audioClip;
    [SerializeField] private AudioClip specialAudioClip;
    [SerializeField] private AudioClip badAudioClip;
    private float positiony;
    // Start is called before the first frame update
    void Start()
    {
        Invoke("Destroy", aliveTime);
        positiony = transform.position.y;
        transform.Translate(0, -3, 0);
    }

    // Update is called once per frame
    void Update()
    {
        if (alive)
        {
            if (positiony > transform.position.y)
            {
                transform.Translate(0, Time.deltaTime * 10, 0);
            }
            else
            {
                GetComponent<BoxCollider2D>().enabled = true;
                transform.position = new Vector2(transform.position.x, positiony);
            }
        }
    }
    public void hit()
    {
        GManager.instance.shootingScore += (int)(score * GManager.instance.comboExtraMulti);
        bobTargetSummoner.positionIsUsing[id] = false;
        if(score == 5) AudioSource.PlayClipAtPoint(specialAudioClip, transform.position);
        else if(score == -2) AudioSource.PlayClipAtPoint(badAudioClip, transform.position);
        else AudioSource.PlayClipAtPoint(audioClip, transform.position);
        StartCoroutine("breakObject");
    }
    void Destroy()
    {
        alive = false;
        StartCoroutine("destroy");
    }
    IEnumerator destroy()
    {
        while (true)
        {
            if (positiony < transform.position.y + 3)
            {
                transform.Translate(0, -Time.deltaTime * 10, 0);
                yield return new WaitForSeconds(0);
            }
            else
            {
                bobTargetSummoner.positionIsUsing[id] = false;
                Destroy(gameObject);
                break;
            }
        }
    }
    IEnumerator breakObject()
    {
        alive = false;
        CancelInvoke("Destroy");
        gameObject.tag = "Untagged";
        Rigidbody2D rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = 1;
        // 下方向への軽い力
        float downForce = -Random.Range(3f, 5f);
        // 左右どちらかランダムな方向に力
        float sideForce = Random.Range(-2f, 2f);
        // ランダムな回転
        float torque = Random.Range(-5f, 5f);
        rb.AddForce(new Vector2(sideForce, -downForce), ForceMode2D.Impulse);
        rb.AddTorque(torque, ForceMode2D.Impulse);
        yield return new WaitForSeconds(2);
        Destroy(gameObject);
    }
}
