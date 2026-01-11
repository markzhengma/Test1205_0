using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SceneController : MonoBehaviour
{
    public GameObject Collectible;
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

    public void DeactivateScene()
    {
        gameObject.GetComponent<Animator>().SetTrigger("deactivate");
    }

    public void ActivateCollectible()
    {
        Collectible.GetComponent<CollectibleController>().Activate();
    }
}
