using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SceneSelection : MonoBehaviour
{
     public bool bicudoSelect;
     public bool araraSelect;
     public bool cabecaSelect;
    public bool selectOn;
    // Start is called before the first frame update
    void Start()
    {
        bicudoSelect = false;
        araraSelect = false;
        cabecaSelect = false;
        selectOn = false;
    }

    // Update is called once per frame
    void Update()
    {
        if (bicudoSelect || araraSelect ||  cabecaSelect)
        {
            selectOn = true;
        }
        else
        {
            selectOn = false;
        }
    }
}
