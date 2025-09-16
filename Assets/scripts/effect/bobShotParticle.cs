using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class bobShotParticle : MonoBehaviour
{
    private ParticleSystem particle;

    // Start is called before the first frame update
    void Start()
    {
        particle = GetComponent<ParticleSystem>();
        particle.Play();
        StartCoroutine("particleStop");
    }

    // Update is called once per frame
    void Update()
    {

    }
    IEnumerator particleStop()
    {
        yield return new WaitForSeconds(0.05f);
        particle.Stop();
        yield return new WaitForSeconds(1);
        Destroy(gameObject);
    }
}
