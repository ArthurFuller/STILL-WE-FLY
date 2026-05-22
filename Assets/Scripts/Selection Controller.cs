using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SelectionController : MonoBehaviour
{
    [SerializeField] Animator animator;


    void Start()
    {
        animator = GetComponent<Animator>();
    }

    private void OnMouseEnter()
    {
        animator.SetBool("IsRunning", true);
    }

    private void OnMouseExit()
    {
        animator.SetBool("IsRunning", false);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
