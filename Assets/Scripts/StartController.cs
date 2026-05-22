using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using UnityEngine.EventSystems;

public class StartController : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField] private Sprite[] frames;

    private bool isPlay;
    private Image image;

    public LevelLoader levelLoader;
    [SerializeField] AudioSource hover;
    [SerializeField] AudioSource pressed;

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
        if (tag == "Iniciar")
        {
            levelLoader.Transition(1f, "SelectionScene");
            pressed.Play();
        }
        else if (tag == "Controles")
        {
            levelLoader.Transition(1f, "ControlsScene");
            pressed.Play();
        }
        else if (tag == "TelaPrincipal")
        {
            pressed.Play();
            levelLoader.Transition(1f, "StartScene");
        }
        else if (tag == "Reiniciar1")
        {
            pressed.Play();
            levelLoader.Transition(1f, "Game1Scene");
        }
        else if (tag  == "Reiniciar2")
        {
            pressed.Play();
            levelLoader.Transition(1f, "Game2Scene");
        }
        else if (tag == "Reiniciar3")
        {
            pressed.Play();
            levelLoader.Transition(1f, "Game3Scene");
        }
        else if (tag == "Voltar")
        {
            pressed.Play();
            levelLoader.Transition(1f, "StartScene");
        }
        else if (tag == "Sair")
        {
            pressed.Play();
            SairDoJogo();
        }
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        isPlay = true;
        hover.Play();

    }

    public void OnPointerExit(PointerEventData eventData)
    {
        isPlay = false;
    }

    public void SairDoJogo()
    {
        Debug.Log("Saiu");
        Application.Quit();
    }
}
