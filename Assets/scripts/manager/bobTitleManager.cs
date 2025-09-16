using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class bobTitleManager : MonoBehaviour
{
    [SerializeField] private GameObject howtoplay1;
    [SerializeField] private GameObject howtoplay2;
    private int tabcount = 0;
    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        if (tabcount == 1)
        {
            howtoplay1.SetActive(true);
            if (Input.GetKeyDown(KeyCode.Tab)) tabcount++;
        }
        else if (tabcount == 2)
        {
            howtoplay1.SetActive(false);
            howtoplay2.SetActive(true);
            if (Input.GetKeyDown(KeyCode.Tab)) tabcount = 0;
        }
        else
        {
            howtoplay2.SetActive(false);
        }
    }
    public void howtoplay()
    {
        tabcount = 1;
    }
}
