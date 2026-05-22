using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AlertaController : MonoBehaviour
{
    private float speedAlpha = 2f;
    private float minAlpha = 0.2f;
    private float maxAlpha = 1f;
    private float timer = 3.2f;

    SpriteRenderer sr;

    // Start is called before the first frame update
    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
    }

    // Update is called once per frame
    void Update()
    {
        Piscando();
    }

    private void Piscando()
    {
        float range = maxAlpha - minAlpha;
        float alpha = Mathf.PingPong(Time.time * speedAlpha, range) + minAlpha;

        Color color = sr.color;
        color.a = alpha;
        sr.color = color;

        timer -= Time.deltaTime;

        if (timer <= 0 )
        {
            Destroy(gameObject);
        }
    }
}
