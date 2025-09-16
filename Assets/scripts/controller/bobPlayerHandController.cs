using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class bobPlayerHandController : MonoBehaviour
{
    [SerializeField] GameObject target;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        Vector2 direction = target.transform.position - transform.position;
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler((target.transform.position.y-5)*-5, 0, angle - 90);
    }
}
