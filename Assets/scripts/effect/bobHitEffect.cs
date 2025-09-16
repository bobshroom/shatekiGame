using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class bobHitEffect : MonoBehaviour
{
    private Vector2 moveVector;
    public float x;
    public float y;
    public float g;
    public float time;
    private SpriteRenderer spriteRenderer;
    // Start is called before the first frame update
    void Start()
    {
        moveVector = new Vector2(Random.Range(-x, x), Random.Range(y/2, y));
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        transform.Translate(moveVector);
        moveVector.y -= Time.deltaTime * g;
        time -= Time.deltaTime;
        if (time < 0)
        {
            spriteRenderer.color -= new Color(0, 0, 0, Time.deltaTime * 3);
            if (spriteRenderer.color.a < 0)
            {
                Destroy(gameObject);
            }
        }
    }
}
