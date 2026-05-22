using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class UIAnimationPlaca : MonoBehaviour, IPointerClickHandler
{
    [SerializeField] private Sprite[] frames;
    [SerializeField] private float frameRate;

    private Image image;
    private bool isPlay;
    private bool notExit;

    public float swingAngle = 15f;      
    public float swingSpeed = 2f;       

    private float initialRotationZ;

    [SerializeField] SceneSelection animationBird;
    

    private void Start()
    {
        isPlay = false;
        notExit = false;
        image = GetComponent<Image>();
        initialRotationZ = transform.eulerAngles.z;
    }
    private void Update()
    {
        if (animationBird.araraSelect && tag == "Arara")
        {
            float angle = Mathf.Sin(Time.time * swingSpeed) * swingAngle;
            transform.rotation = Quaternion.Euler(0, 0, initialRotationZ + angle);
        }
        else if (animationBird.bicudoSelect && tag == "Bicudo")
        {
            float angle = Mathf.Sin(Time.time * swingSpeed) * swingAngle;
            transform.rotation = Quaternion.Euler(0, 0, initialRotationZ + angle);
        }
        else if (animationBird.cabecaSelect && tag == "Cabeca")
        {
            float angle = Mathf.Sin(Time.time * swingSpeed) * swingAngle;
            transform.rotation = Quaternion.Euler(0, 0, initialRotationZ + angle);
        }
        else
        {
            transform.rotation = Quaternion.Euler(0, 0, 0);
        }



    }

    public void OnPointerClick(PointerEventData eventData)
    {
        isPlay = true;
    }
}

