using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class pauseButtons1 : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField] private Sprite[] frames;

    private bool isPlay;
    private Image image;

    public LevelLoader levelLoader;
    public GameController1 gameController;

    [SerializeField] AudioSource audioSource1;
    [SerializeField] AudioSource audioSource2;
     
    Button btn;

    // Start is called before the first frame update
    void Start()
    {
        isPlay = false;
        btn = GetComponent<Button>();
        btn.onClick.AddListener(GoScene);
        image = GetComponent<Image>();
    }

    // Update is called once per frame
    void Update()
    {
        if (isPlay)
        {
            image.sprite = frames[1];
        }
        else
        {
            image.sprite = frames[0];
        }
    }

    private void GoScene()
    {
        if (tag == "Play")
        {
            audioSource2.Play();
            gameController.PauseScreen();
        }
        else if (tag == "Menu")
        {
            audioSource2.Play();
            Time.timeScale = 1.0f;
            levelLoader.Transition(1f, "StartScene");
        }
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        isPlay = true;
        audioSource1.Play();
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        isPlay = false;
    }
}
