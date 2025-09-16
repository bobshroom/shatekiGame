using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class bobPlayerController : MonoBehaviour
{
    bobTargetController targetController = null;
    private bool inTarget = false;
    public bool scary = false;
    [SerializeField] public GameObject angryGuy;
    [SerializeField] public GameObject angryGuy2;
    [SerializeField] private GameObject hitEffect;
    [SerializeField] private GameObject shotParticle;
    private bool isParticleActive = false;
    [SerializeField] private Sprite crosshair1;
    [SerializeField] private Sprite crosshair2;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        GetComponent<SpriteRenderer>().sprite = crosshair1;
        if (!scary && GManager.instance.isplay)
        {
            Vector2 m_pos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            transform.position = m_pos;
            if (Input.GetMouseButtonDown(0))
            {
                GetComponent<SpriteRenderer>().sprite = crosshair2;
                SoundManager.Instance.PlaySE("shot", transform.position);
                if (inTarget) //死体撃ちをしてもコンボが途切れないバグがあるが面白いので放置
                {
                    if (targetController != null && targetController.alive)
                    {
                        isParticleActive = true;
                        targetController.hit();
                        GameObject instant = Instantiate(hitEffect);
                        instant.transform.position = transform.position;
                        if (targetController.bat)
                        {
                            StartCoroutine(angry(targetController.angryTime));
                            GManager.instance.combo = -1;
                            isParticleActive = false;
                        }

                        GManager.instance.combo++;
                        if (isParticleActive)
                        {
                            GameObject particle = Instantiate(shotParticle);
                            particle.transform.position = transform.position;
                        }
                    }
                    else
                    {
                        Debug.LogError("ターゲットが指定されていません。\nまたは死体蹴りをしています。");
                        GManager.instance.combo = 0;
                    }
                }
                else
                {
                    GManager.instance.combo = 0;
                }
            }
        }
    }
    void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.tag == "target")
        {
            CancelInvoke("ExitTarget");
            Invoke("ExitTarget", 0.1f);
            inTarget = true;
            targetController = collision.GetComponent<bobTargetController>();
        }
    }
    void ExitTarget()
    {
        inTarget = false;
    }
    IEnumerator angry(float time)
    {
        angryGuy.GetComponent<bobAngryGuyController>().summon();
        angryGuy2.GetComponent<bobAngryGuyController>().summon();
        scary = true;
        yield return new WaitForSeconds(time);
        scary = false;
    }
}
