using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SceneController : MonoBehaviour
{
    public GameObject Collectible;
    public GameObject ProgressManager;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void ActivateScene()
    {
        gameObject.GetComponent<Animator>().SetTrigger("activate");
    }

    public void DeactivateScene(bool isProgressUpdated)
    {
        gameObject.GetComponent<Animator>().SetTrigger("deactivate");
        if(isProgressUpdated)
        {
            UpdateProgressInManager();
        }
    }

    public void ActivateCollectible()
    {
        Collectible.GetComponent<CollectibleController>().Activate();
    }

    public void UpdateProgressInManager()
    {
        ProgressManager.GetComponent<ProgressManager>().UpdateProgress();
    }
}
