using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;


public class PlayerController : MonoBehaviour
{
    [Header("Player Settings")]
    [SerializeField] float speed;
    //[SerializeField] float fallSpeedX = -0.5f;
    //[SerializeField] float fallSpeedY = -0.8f;

    [SerializeField] Image VidaOn;
    [SerializeField] Image VidaOff;

    [SerializeField] Image VidaOn2;
    [SerializeField] Image VidaOff2;

    [SerializeField] Image VidaOn3;
    [SerializeField] Image VidaOff3;

    [SerializeField] Image VidaOn4;
    [SerializeField] Image VidaOff4;

    [SerializeField] Image VidaOn5;
    [SerializeField] Image VidaOff5;

    [SerializeField] SpriteRenderer player;
    [SerializeField] GameController gameController;
    [SerializeField] GameObject explosao;
    [SerializeField] GameObject parede;
    [SerializeField] AudioSource dano;
    [SerializeField] AudioSource coletavel;
    [SerializeField] AudioSource vida;
    [SerializeField] AudioSource morte;
    [SerializeField] LevelLoader levelLoader;

    private Vector2 move;
    private int life;
    [SerializeField] private int lifeMax;
    public bool alive;
    private int recurso;
    private bool gameOver;
    private bool venceu;
    public int pontosVencer;

    private bool recebeDano;
    private float timerDano = 2f;
    private float speedAlpha = 2f;
    private float minAlpha = 0.2f;
    private float maxAlpha = 1f;

    public float rotationSpeed = 50000f;      
    public float moveSpeed = 0.5f;          
    public float fallSpeed = 20.0f;         

    Rigidbody2D rb;
    SpriteRenderer sr;
    public Animator anim;

    private void Awake()
    {
        Application.targetFrameRate = 60;
        QualitySettings.vSyncCount = 1;
    }

    // Start is called before the first frame update
    void Start()
    {
        venceu = false;
        gameOver = true;
        alive = true;
        recebeDano = false;
        life = lifeMax;
        recurso = 0;

        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();        
    }

    // Update is called once per frame
    void Update()
    {
        if (!gameController.isPaused)
        {
            Venceu();
            GameOver();
            RecebeDano();
            ControleVida();
            Debug.Log(life);

            if (alive)
            {
                move = new Vector2(Input.GetAxisRaw("Horizontal") * speed, Input.GetAxisRaw("Vertical") * speed);

                if (venceu)
                {
                    speed = 4;
                    move = Vector2.right * speed;

                    if (transform.position.x >= 7.64f)
                    {
                        levelLoader.Transition(2, "TheEndScene");
                    }
                }
            }

            if (gameController.modoChama)
            {
                anim.SetBool("ChamasOn", true);
            }
            else
            {
                anim.SetBool("ChamasOn", false);
            }
        }

    }

    private void FixedUpdate()
    {
        rb.velocity = move.normalized * speed;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!venceu)
        {
            if (recebeDano == false)
            {
                if (collision.tag == "Labareda" || collision.tag == "Galho" || collision.tag == "Arvore" || collision.tag == "Chamas")
                {
                    life -= 1;
                    dano.Play();
                    recebeDano = true;
                }
            }
        }

        if (collision.tag == "Coletavel")
        {
            recurso++;
            coletavel.Play();
            Destroy(collision.gameObject);
        }

        if (collision.tag == "Minhoca")
        {
            if (life == 4)
            {
                vida.Play();
                life = 5;
            }
            else if (life == 3)
            {
                vida.Play();
                life = 4;
            }
            else if (life == 2)
            {
                vida.Play();
                life = 3;
            }
            else if (life == 1)
            {
                vida.Play();
                life = 2;
            }
            else if (life >= lifeMax)
            {
                coletavel.Play();
                recurso++;
            }
            Destroy(collision.gameObject);
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {

        if (venceu)
        {
            Destroy(collision.gameObject);
        }
    }

    public void GameOver()
    {
        if (alive == false && gameOver == true)
        {
            speed = 0f;
            gameOver = false;
            float posX = player.transform.position.x;
            float posY = player.transform.position.y;
            GameObject tempExplosao = Instantiate(explosao);
            tempExplosao.transform.position = new Vector3(posX, posY, 0.0f);
            morte.Play();
            Destroy(tempExplosao.gameObject, 0.5f);
        }
    }

    public int Recurso()
    {
        return recurso;
    }

    private void ControleVida()
    {
        if (life == 5)
        {
            VidaOn.enabled = true;
            VidaOff.enabled = false;

            VidaOn2.enabled = true;
            VidaOff2.enabled = false;

            VidaOn3.enabled = true;
            VidaOff3.enabled = false;

            VidaOn4.enabled = true;
            VidaOff4.enabled = false;

            VidaOn5.enabled = true;
            VidaOff5.enabled = false;
        }
        else if (life == 4)
        {
            VidaOn.enabled = true;
            VidaOff.enabled = false;

            VidaOn2.enabled = true;
            VidaOff2.enabled = false;

            VidaOn3.enabled = true;
            VidaOff3.enabled = false;

            VidaOn4.enabled = true;
            VidaOff4.enabled = false;

            VidaOn5.enabled = false;
            VidaOff5.enabled = true;
        }
        else if (life == 3)
        {
            VidaOn.enabled = true;
            VidaOff.enabled = false;

            VidaOn2.enabled = true;
            VidaOff2.enabled = false;

            VidaOn3.enabled = true;
            VidaOff3.enabled = false;

            VidaOn4.enabled = false;
            VidaOff4.enabled = true;

            VidaOn5.enabled = false;
            VidaOff5.enabled = true;
        }
        else if (life == 2)
        {
            VidaOn.enabled = true;
            VidaOff.enabled = false;

            VidaOn2.enabled = true;
            VidaOff2.enabled = false;

            VidaOn3.enabled = false;
            VidaOff3.enabled = true;

            VidaOn4.enabled = false;
            VidaOff4.enabled = true;

            VidaOn5.enabled = false;
            VidaOff5.enabled = true;

        }
        else if (life == 1)
        {
            VidaOn.enabled = true;
            VidaOff.enabled = false;

            VidaOn2.enabled = false;
            VidaOff2.enabled = true;

            VidaOn3.enabled = false;
            VidaOff3.enabled = true;

            VidaOn4.enabled = false;
            VidaOff4.enabled = true;

            VidaOn5.enabled = false;
            VidaOff5.enabled = true;


        }
        else if (life <= 0)
        {
            VidaOn5.enabled = false;
            VidaOff5.enabled = true;

            VidaOn4.enabled = false;
            VidaOff4.enabled = true;

            VidaOn3.enabled = false;
            VidaOff3.enabled = true;

            VidaOn2.enabled = false;
            VidaOff2.enabled = true;

            VidaOn.enabled = false;
            VidaOff.enabled = true;

            alive = false;
            recebeDano = true;
            sr.color = new Color(sr.color.r, sr.color.g, sr.color.b, 0f);
        }
    }

    public bool ReturnAlive()
    {
        return alive;
    }

    private void RecebeDano()
    {
        if (recebeDano)
        {
            float range = maxAlpha - minAlpha;
            float alpha = Mathf.PingPong(Time.time * speedAlpha, range) + minAlpha;

            Color color = sr.color;
            color.a = alpha;
            sr.color = color;

            timerDano -= Time.deltaTime;

            if (timerDano <= 0)
            {
                sr.color = new Color(sr.color.r, sr.color.g, sr.color.b, 1f);
                timerDano = 2f;
                recebeDano = false;
            }
        }
        
    }

    private void Venceu()
    {
        if (recurso >= pontosVencer)
        {
            venceu = true;

        }
    }

}
