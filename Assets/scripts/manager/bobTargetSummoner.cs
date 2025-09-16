using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;

public class bobTargetSummoner : MonoBehaviour
{
    public List<Vector2> targetSummonPosition;
    public static List<bool> positionIsUsing;
    [SerializeField] private GameObject lowTarget;
    [SerializeField] private GameObject lowTarget2;
    [SerializeField] private GameObject highTarget;
    [SerializeField] private GameObject badTarget;
    [SerializeField] private GameObject specialTarget;
    [SerializeField] private Transform targetParent;
    // Start is called before the first frame update
    void Start()
    {
        positionIsUsing = Enumerable.Repeat(false, targetSummonPosition.Count()).ToList();
        StartCoroutine("start");
    }

    // Update is called once per frame
    void Update()
    {

    }
    IEnumerator start()
    {
        /*
        この中にウェーブの詳細を指定する
        第一ウェーブでは練習としてターゲットを低頻度で召喚。祠は出さない。自動消滅もしない。                              
        第二ウェーブでは2つ以上のターゲットが同時に出現する。祠もでる。自動消滅する。                                    15 
        第三ウェーブでは波のようにターゲットが次々と出現する。swotch2を一度だけ出現させる。祠もでる。高速で自動消滅する。   25
        第四ウェーブではターゲットが1～3個同時に出現する。swotch2を二度出現させる。祠もでる。自動消滅する。               35
        第五ウェーブではターゲットが8～10個同時に出現する。ただし、出現頻度はそこまで高くない。              　　　　　　　50
        最終ウェーブではswotch2が3つ出現する。ほかはすべて祠。これが終了するとゲームが終了する。                          58
        */
        GameObject prize;
        float rand;
        // wave 1
        while (60 - bobTimeManager.timeLeft < 10.0f)
        {
            rand = Random.Range(0, 2);
            if (rand == 0) prize = lowTarget;
            else prize = lowTarget2;
            summonTarget(prize, 60, -1);
            yield return new WaitForSeconds(Random.Range(1.2f, 1.5f));
        }
        // wave 2
        while (60 - bobTimeManager.timeLeft < 20.0f)
        {
            for (int i = 0; i < Random.Range(1, 3); i++)
            {
                rand = Random.Range(0, 100);
                if (rand < 15) prize = badTarget;
                else if (rand < 57) prize = lowTarget;
                else prize = lowTarget2;
                summonTarget(prize, -1, -1);
            }
            yield return new WaitForSeconds(Random.Range(0.8f, 1.2f));
        }
        yield return new WaitForSeconds(3.0f);
        // wave 3
        bool swotch2 = false;
        for (int i = 0; i < 5; i++)
        {
            rand = Random.Range(0, 100);
            if (rand < 10 && !swotch2)
            {
                prize = specialTarget;
                swotch2 = true;
            }
            else if (rand < 50) prize = lowTarget;
            else if (rand < 85) prize = lowTarget2;
            else prize = badTarget;
            summonTarget(prize, 1.5f, i);
            yield return new WaitForSeconds(0.25f);
        }
        for (int i = 9; i > 4; i--)
        {
            rand = Random.Range(0, 100);
            if (rand < 10 && !swotch2)
            {
                prize = specialTarget;
                swotch2 = true;
            }
            else if (rand < 50) prize = lowTarget;
            else if (rand < 85) prize = lowTarget2;
            else prize = badTarget;
            summonTarget(prize, 1.5f, i);
            yield return new WaitForSeconds(0.25f);
        }
        for (int i = 10; i < 14; i++)
        {
            rand = Random.Range(0, 100);
            if (rand < 10 && !swotch2)
            {
                prize = specialTarget;
                swotch2 = true;
            }
            else if (rand < 50) prize = lowTarget;
            else if (rand < 85) prize = lowTarget2;
            else prize = badTarget;
            summonTarget(prize, 1.5f, i);
            yield return new WaitForSeconds(0.25f);
        }
        if (!swotch2)
        {
            summonTarget(specialTarget, 1.5f, 14);
        }
        else summonTarget(lowTarget, 1, 14);
        yield return new WaitForSeconds(0.25f);
        // wave 4
        while (60 - bobTimeManager.timeLeft < 42.5f)
        {
            for (int i = 0; i < Random.Range(1, 4); i++)
            {
                rand = Random.Range(0, 100);
                if (rand < 15) prize = badTarget;
                else if (rand < 57) prize = lowTarget;
                else if (rand < 90) prize = lowTarget2;
                else prize = specialTarget;
                summonTarget(prize, -1, -1);
            }
            yield return new WaitForSeconds(Random.Range(0.8f, 1.5f));
        }
        // wave 5
        while (60 - bobTimeManager.timeLeft < 53.0f)
        {
            for (int i = 0; i < Random.Range(8, 10); i++)
            {
                rand = Random.Range(0, 100);
                if (rand < 15) prize = badTarget;
                else if (rand < 57) prize = lowTarget;
                else if (rand < 90) prize = lowTarget2;
                else prize = specialTarget;
                summonTarget(prize, -1, -1);
            }
            yield return new WaitForSeconds(Random.Range(2.0f, 2.5f));
        }
        yield return new WaitForSeconds(1.0f);
        // final wave
        while (true)
        {
            if (60 - bobTimeManager.timeLeft > 58.0f)
            {
                for (int i = 0; i < 3; i++) summonTarget(specialTarget, 1.3f, -1);
                for (int i = 0; i < 12; i++) summonTarget(badTarget, 1.3f, -1);
                yield break;
            }
            else
            {
                yield return null;
            }
        }
        /*float rand = Random.Range(1, 101);
                GameObject prize;
                if (rand < 11) prize = specialTarget;
                else if (rand < 26) prize = badTarget;
                else if (rand < 60) prize = lowTarget;
                else prize = lowTarget2;
                summonTarget(prize, -1, 0);
                yield return new WaitForSeconds(Random.Range(0.2f, 1.0f));*/
        }
    void summonTarget(GameObject type, float aliveTime, int setid)
    {
        if (GManager.instance.isplay)
        {
            List<int> space = new List<int>();
            if (setid == -1)
            {
                for (int i = 0; i < positionIsUsing.Count; i++)
                {
                    if (!positionIsUsing[i]) space.Add(i);
                }
            } else if(!positionIsUsing[setid]) space.Add(setid);
            if (space.Count > 0)
            {
                int id = space[Random.Range(0, space.Count)];
                type.transform.position = targetSummonPosition[id];
                type.GetComponent<bobTargetController>().id = id;
                positionIsUsing[id] = true;
                GameObject instant = Instantiate(type);
                instant.transform.parent = targetParent;
                if (aliveTime != -1) instant.GetComponent<bobTargetController>().aliveTime = aliveTime;
                if (id < 5) instant.GetComponent<SpriteRenderer>().sortingOrder = 0;
                else if (id < 10) instant.GetComponent<SpriteRenderer>().sortingOrder = 2;
                else instant.GetComponent<SpriteRenderer>().sortingOrder = 4;
            }
        }
    }
}
