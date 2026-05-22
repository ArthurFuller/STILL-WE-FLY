using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GalhoController : MonoBehaviour
{
    private float velocidadeRotacao;

    // Start is called before the first frame update
    void Start()
    {
        velocidadeRotacao = Random.Range(0.2f, 0.5f);
    }

    // Update is called once per frame
    void Update()
    {
        transform.Rotate(new Vector3(0, 0, velocidadeRotacao));
    }


}
