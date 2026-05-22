using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements.Experimental;

public class LevelLoader : MonoBehaviour
{
    public Animator trasitionAnim;

    public void Transition(float t, string sceneName)
    {
        StartCoroutine(LoadScene(t, sceneName));
    }

    IEnumerator LoadScene(float t, string sceneName)
    {
        trasitionAnim.SetTrigger("Start");

        yield return new WaitForSeconds(t);

        SceneManager.LoadScene(sceneName);
    }
}
