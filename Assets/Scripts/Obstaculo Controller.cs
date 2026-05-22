using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class ObstaculoController : MonoBehaviour
{
    [SerializeField] float speed = 4.0f;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        transform.position += Vector3.left * Time.deltaTime * speed;
    }
}
