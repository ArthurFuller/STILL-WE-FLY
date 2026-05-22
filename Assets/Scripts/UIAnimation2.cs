using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using static Unity.Collections.AllocatorManager;

public class UIAnimation2 : MonoBehaviour, IPointerClickHandler
{
    [SerializeField] private Sprite[] frames;
    [SerializeField] private float frameRate;

    private Image image;
    private bool isPlay;
    private int currentFrame;


    [SerializeField] SceneSelection animationBird;
    [SerializeField] AudioSource click;

    private void Start()
    {
        currentFrame = 0;
        image = GetComponent<Image>();
        StartCoroutine(PlayImage(frameRate));
    }
    private void Update()
    {
        if (animationBird.bicudoSelect == false)
        {
            isPlay = false;

            if (isPlay == false)
            {
                image.sprite = frames[0];
            }
        }
    }


    /*public void OnPointerEnter(PointerEventData eventData)
    {
        isPlay = true;       
    }*/

    public void OnPointerExit(PointerEventData eventData)
    {
        isPlay = false;
        image.sprite = frames[0];
    }

    IEnumerator PlayImage(float t)
    {
        if (isPlay)
        {
            currentFrame++;

            if (currentFrame > frames.Length - 1)
            {
                currentFrame = 0;
            }

            image.sprite = frames[currentFrame];


        }

        yield return new WaitForSeconds(t);

        StartCoroutine(PlayImage(t));

    }

    public void OnPointerClick(PointerEventData eventData)
    {
        animationBird.bicudoSelect = true;

        if (animationBird.bicudoSelect == true)
        {
            isPlay = true;
            click.Play();
            animationBird.araraSelect = false;
            animationBird.cabecaSelect = false;
        }
        
        
    }
}
