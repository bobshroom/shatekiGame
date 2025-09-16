using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class bobAngryGuyController : MonoBehaviour
{
    private Vector2 startPosition;
    [SerializeField] private float moveWide;
    [SerializeField] private int cutnumber;
    // Start is called before the first frame update
    void Start()
    {
        startPosition = transform.position;
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        
    }
    public void summon()
    {
        StartCoroutine("angrymove");
    }
    IEnumerator angrymove()
    {
        transform.position = startPosition;
        if (cutnumber == 0)
        {

            while (transform.position.x > 1.0f)
            {
                transform.position = new Vector2(transform.position.x - 30 * Time.deltaTime, transform.position.y);
                yield return null;
            }
            while (transform.position.x > -1.0f)
            {
                transform.position = new Vector2(transform.position.x - 1.5f * Time.deltaTime, transform.position.y);
                yield return null;
            }
            while (transform.position.x > -20.0f)
            {
                transform.position = new Vector2(transform.position.x - 30 * Time.deltaTime, transform.position.y);
                yield return null;
            }
        }
        else
        {
            yield return new WaitForSeconds(1.5f);
            while (transform.position.x > 1.0f)
            {
                transform.position = new Vector2(transform.position.x - 30 * Time.deltaTime, transform.position.y);
                yield return null;
            }
            while (transform.position.x > -1.0f)
            {
                transform.position = new Vector2(transform.position.x - 1.5f * Time.deltaTime, transform.position.y);
                yield return null;
            }
            while (transform.position.x > -20.0f)
            {
                transform.position = new Vector2(transform.position.x - 30 * Time.deltaTime, transform.position.y);
                yield return null;
            }
        }
    }
}
