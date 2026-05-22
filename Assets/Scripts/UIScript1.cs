using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;


public class UIScript1 : MonoBehaviour
{
    [SerializeField] PlayerController1 player;
    [SerializeField] TextMeshProUGUI textRecurso;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        textRecurso.text = player.Recurso().ToString();
    }
}
