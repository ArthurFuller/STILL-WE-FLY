using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ChamasController : MonoBehaviour
{
    private float speed = 0.5f;
    private float maxPos = -5.40f;
    private float minPos = -15.0f;
    //private float timerEntrar = 10f;
    private float timerSair = 4f;
    private bool timerSairOn;

    private enum Estado { Entrando, Esperando, Saindo }
    private Estado estadoAtual = Estado.Entrando;


    //[SerializeField] GameObject timerChama;

    Rigidbody2D rb;

    private void Awake()
    {
        Application.targetFrameRate = 60;
        QualitySettings.vSyncCount = 1;
    }

    // Start is called before the first frame update
    void Start()
    {
        timerSair = 4f;
        rb = GetComponent<Rigidbody2D>();
        timerSairOn = false;       
    }

    // Update is called once per frame
    void Update()
    {
        //Debug.Log(timerSair);

    }

    private void FixedUpdate()
    {
        EntrarNaCena();
    }

    private void EntrarNaCena()
    {
        //    transform.position += Vector3.right * speed * Time.fixedDeltaTime;

        //if (transform.position.x >= maxPos)
        //{
        //    speed = 0f;
        //    timerSairOn = true;

        //    if (timerSairOn)
        //    {
        //        timerSair -= Time.fixedDeltaTime;

        //        if (timerSair <= 0)
        //        {
        //            speed = -0.5f;
        //            transform.position += Vector3.left * speed * Time.fixedDeltaTime                 ;
        //            timerSairOn = false;
        //        }
        //    }
        //}
        //else if (transform.position.x <= minPos)
        //{
        //    speed = 0f;
        //    timerSair = 4f;
        //    Destroy(gameObject);            
        //}
        Vector2 pos = rb.position;

        switch (estadoAtual)
        {
            case Estado.Entrando:
                pos += Vector2.right * speed * Time.fixedDeltaTime;
                if (pos.x >= maxPos)
                {
                    pos.x = maxPos;
                    estadoAtual = Estado.Esperando;
                    timerSair = 4f;
                }
                break;

            case Estado.Esperando:
                timerSair -= Time.fixedDeltaTime;
                if (timerSair <= 0f)
                {
                    estadoAtual = Estado.Saindo;
                }
                break;

            case Estado.Saindo:
                pos += Vector2.left * speed * Time.fixedDeltaTime;
                if (pos.x <= minPos)
                {
                    Destroy(gameObject);
                    return;
                }
                break;
        }

        rb.MovePosition(pos);
    
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Labareda" || collision.gameObject.tag == "Coletavel" || collision.gameObject.tag == "Minhoca")
        {
            Destroy(collision.gameObject);
        }
    }
}
