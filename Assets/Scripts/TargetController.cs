using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TargetController : MonoBehaviour
{
    public GameObject Indicator;
    public GameObject TargetScene;
    public GameObject ProgressManager;
    // Start is called before the first frame update
    void Start()
    {
        Indicator.SetActive(false);
        TargetScene.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    // public void ActivateScene()
    // {
    //     Indicator.SetActive(false);
    //     TargetScene.SetActive(true);
    //     gameObject.GetComponent<Animator>().SetTrigger("enter");
    // }
    // public void DeactivateScene()
    // {
    //     Indicator.SetActive(false);
    //     gameObject.GetComponent<Animator>().SetTrigger("exit");
    //     // ProgressManager.GetComponent<ProgressManager>().UpdateProgress();
    // }

    public void ActivateTarget()
    {
        gameObject.GetComponent<Animator>().SetTrigger("activate");
    }
    public void DeactivateTarget(bool isProgressUpdated)
    {
        TargetScene.GetComponent<SceneController>().DeactivateScene(isProgressUpdated);
        gameObject.GetComponent<Animator>().SetTrigger("deactivate");
    }

    public void ActivateScene()
    {
        TargetScene.GetComponent<SceneController>().ActivateScene();
    }
}
