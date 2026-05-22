using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;


public class GameController1 : MonoBehaviour
{
    [Header("Prefab Config")]
    [SerializeField] GameObject [] obstaculo;
    [SerializeField] GameObject[] item;
    [SerializeField] GameObject [] recurso;
    [SerializeField] GameObject alerta;
    [SerializeField] GameObject Chamas;
    [SerializeField] GameObject explosao;

    [Header("Script Config")]
    [SerializeField] GameObject player;
    [SerializeField] PlayerController1 playerController;

    [Header("Script Config")]
    [SerializeField] AudioSource modoNormal;
    [SerializeField] AudioSource modoChamas;



    public LevelLoader levelLoader;


    //[SerializeField] float posMinObstaculo = -3.20f;
    //[SerializeField] float posMaxObstaculo = -0.84f;

    [SerializeField] float posMinItem = -7.0f;
    [SerializeField] float posMaxItem = 6.0f;

    [SerializeField] float posMinRec = -3.8f;
    [SerializeField] float posMaxRec = 4.0f;

    private int counter;
    private float timer = 1.0f;

    private float timerChamas;
    public bool modoChama;
    private bool iniciarDestroy;
    private float timerDestroy;
    private bool gameOver;
    float normalVolume;
    float chamasVolume;
   

    public bool isPaused;
    public GameObject pausePanel;
    public GameObject mouse;

    //private bool spawnItem;
    //private bool spawnLabareda;

    private void Awake()
    {
        Application.targetFrameRate = 60;
        QualitySettings.vSyncCount = 1;
    }

    // Start is called before the first frame update
    void Start()
    {
        Time.timeScale = 1f;
        iniciarDestroy = false;
        modoChama = false;
        timerChamas = 25f;
        timerDestroy = 36f;
        counter = 0;

        if (!isPaused)
        {
            StartCoroutine(RespawnObstaculo());
            StartCoroutine(Counter(timer));
            StartCoroutine(RespawnItem());
        }

    }

    // Update is called once per frame
    void Update()
    { 

        if (Input.GetKeyDown(KeyCode.Tab))
        {
            PauseScreen();
        }

        if (!isPaused)
        {
            TrocarAudio();
            SpawnRecurso();
            RespawnItem();
            timerChamas -= Time.deltaTime;

            if (playerController.alive == false)
            {
                gameOver = true;

                if (gameOver)
                {
                    StartCoroutine(ChangeScene());
                    gameOver = false;
                }
            }

            if (timerChamas <= 0)
            {
                SpawnChama();
                timerChamas = Random.Range(60f, 90f);
                iniciarDestroy = true;
            }

            if (iniciarDestroy)
            {
                timerDestroy -= Time.deltaTime;

                if (timerDestroy <= 0)
                {
                    modoChama = false;
                    iniciarDestroy = false;
                    timerDestroy = 36f;
                }
            }
        }

        
    }

    IEnumerator RespawnObstaculo()
    {
        float posY = Random.Range(-0.84f, -3.20f);
        Debug.Log(posY);
        yield return new WaitForSeconds(Random.Range(1.5f, 3.0f));
        GameObject tempObstaculo = Instantiate(obstaculo[Random.Range(0,2)]);
        tempObstaculo.transform.position = new Vector3(14f, posY, 0.0f);
        if (modoChama)
        {
            Destroy(tempObstaculo, 0.1f);
        }else
        {
            Destroy(tempObstaculo, 5.0f);
        }
            

        StartCoroutine(RespawnObstaculo());
    }

    IEnumerator RespawnItem()
    {
        float posX = Random.Range(posMinItem, posMaxItem);
        float timer;
        
        if (modoChama)
        {
            timer = Random.Range(0.5f, 1f);
        }
        else
        {
            timer = Random.Range(2.5f, 3.2f);
        }
        yield return new WaitForSeconds(timer);

        if (modoChama)
        {
            GameObject tempItem = Instantiate(item[1]);
            tempItem.transform.position = new Vector3(posX, 11.0f, 0.0f);
            Destroy(tempItem, 7.0f);
        }
        else
        {
            GameObject tempItem = Instantiate(item[Random.Range(0, 2)]);
            tempItem.transform.position = new Vector3(posX, 13.0f, 0.0f);
            GameObject tempAlerta = Instantiate(alerta);
            tempAlerta.transform.position = new Vector3(tempItem.transform.position.x, 4.15f);
            Destroy(tempItem, 7.0f);
        }

        StartCoroutine(RespawnItem());
    }

    IEnumerator Counter(float t)
    {
        yield return new WaitForSeconds(t);
        
        counter++;

        StartCoroutine(Counter(t));
    }


    IEnumerator ChangeScene()
    {
        yield return new WaitForSeconds(1.8f); 
        
        if (player.gameObject.tag == "AraraGame")
        {
            levelLoader.Transition(2, "GameOverScene");
        }
        else if (player.gameObject.tag == "CabecaGame")
        {
            levelLoader.Transition(2, "GameOver3Scene");
        }
        
    }

    public void PauseScreen()
    {
        if (isPaused)
        {
            isPaused = false;
            Time.timeScale = 1f;
            pausePanel.SetActive(false);
            mouse.SetActive(false);
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
        else
        {
            isPaused = true;
            Time.timeScale = 0f;
            pausePanel.SetActive(true);
            mouse.SetActive(true);
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
    }

   
    private void SpawnRecurso()
    {
        float posY = Random.Range(posMinRec, posMaxRec);

        if (counter >= 10)
        {
            int chance = Random.Range(1, 37);
            if (chance >= 1 && chance <= 22)
            {
                GameObject tempRecurso = Instantiate(recurso[Random.Range(0,2)]);
                tempRecurso.transform.position = new Vector3(12.0f, posY, 0.0f);
                Destroy(tempRecurso, 8.0f);
            }
            counter = 0;
        }
        
    }

    public void SpawnChama()
    {
        GameObject tempChama = Instantiate(Chamas);
        tempChama.transform.position = new Vector3(-14.8f, 0.0f, 0.0f);
        modoChama = true;
    }          

    public bool ReturnModoChama()
    {
        return modoChama;
    }

    public bool TrocarSprite()
    {
        return modoChama;
    } 
    
    public void TrocarAudio()
    {


        if (modoChama)
        {
            normalVolume = (modoNormal.volume -= 0.30f * Time.deltaTime);
            

            if (normalVolume <= 0)
            {
                normalVolume = 0;
                chamasVolume = (modoChamas.volume += 0.010f * Time.deltaTime);
            }

            if (chamasVolume >= 0.120f)
            {
                chamasVolume = 0.120f;
            }
        }
        else
        {
            chamasVolume = (modoChamas.volume -= 0.090f * Time.deltaTime);
            if (chamasVolume <= 0) chamasVolume = 0;

            normalVolume = (modoNormal.volume += 0.10f * Time.deltaTime);
            if (normalVolume >= 0.370f) normalVolume = 0.370f;
        }
    }
}
