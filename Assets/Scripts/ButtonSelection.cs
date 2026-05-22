using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class ButtonSelection : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{

    [SerializeField] SceneSelection animationBird;
    [SerializeField] private Sprite[] frames;
    [SerializeField] AudioSource hover;
    [SerializeField] AudioSource pressed;

    private bool isPlay1;
    private bool isPlay2;
    private Image image;

    public LevelLoader levelLoader;

    Button btn;

    // Start is called before the first frame update
    void Start()
    {
        isPlay1 = false;
        isPlay2 = false;
        btn = GetComponent<Button>();
        btn.onClick.AddListener(GoScene);
        image = GetComponent<Image>();

    }

    private void Update()
    {
        Debug.Log(animationBird);

        if (animationBird.selectOn && tag == "Jogar")
        {
            image.sprite = frames[0];
            image.color = new Color(255, 255, 255, 255);

            if (isPlay1)
            {
                image.sprite = frames[1];
                image.color = new Color(255, 255, 255, 255);
            }
            else
            {
                image.sprite = frames[0];
                image.color = new Color(157, 157, 157, 255);
            }
        }

        if (isPlay2 && tag == "Voltar")
        {
            image.sprite = frames[1];
        }
        else if (isPlay2 == false && tag == "Voltar")
        {
            image.sprite = frames[0];
        }    
    }
    private void GoScene()
    { 
        if (tag == "Jogar")
        {
            if (animationBird.araraSelect)
            {
                pressed.Play();
                levelLoader.Transition(1f, "StoryScene");
            }
            else if (animationBird.bicudoSelect)
            {
                pressed.Play();
                levelLoader.Transition(1f, "Story2Scene");
            }
            else if (animationBird.cabecaSelect)
            {
                pressed.Play();
                levelLoader.Transition(1f, "Story3Scene");
            }
        }
        else
        {
            pressed.Play();
            levelLoader.Transition(1f, "StartScene");
        }

    }



    public void OnPointerEnter(PointerEventData eventData)
    {
        if (tag == "Jogar")
        {
            if (animationBird.selectOn)
            {
                isPlay1 = true;
                hover.Play();
            }
        }
        else
        {
            isPlay2 = true;
            hover.Play();
        }

    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (tag == "Jogar")
        {
            if (animationBird.selectOn)
            {
                isPlay1 = false;
            }
        }
        else
        {
            isPlay2 = false;
        }

    }
}
