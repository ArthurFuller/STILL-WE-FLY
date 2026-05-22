using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class LogoController : MonoBehaviour
{
    public float swingAngle = 8f;
    public float swingSpeed = 2f;

    private float initialRotationZ;
    private Image image;

    // Start is called before the first frame update
    void Start()
    {

        image = GetComponent<Image>();
        initialRotationZ = transform.eulerAngles.z;
    }

    // Update is called once per frame
    void Update()
    {
        float angle = Mathf.Sin(Time.time * swingSpeed) * swingAngle;
        transform.rotation = Quaternion.Euler(0, 0, initialRotationZ + angle);
    }
}
