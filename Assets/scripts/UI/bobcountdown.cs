using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.Mathematics;
using UnityEngine;

public class bobcountdown : MonoBehaviour
{
    private int countdown;
    private TextMeshProUGUI textMeshProUGUI;
    // Start is called before the first frame update
    void Start()
    {
        textMeshProUGUI = GetComponent<TextMeshProUGUI>();
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        countdown = (int)bobTimeManager.waitTime;
        if(countdown >= 1) textMeshProUGUI.text = (countdown).ToString();
        else
        if (countdown <= 0)
        {   
            textMeshProUGUI.text = "Start!";
            Invoke("destroy", 0.5f);
        }
    }
    void destroy()
    {
        Destroy(gameObject);
    }
}
