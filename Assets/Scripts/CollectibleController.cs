using System;
using System.Collections;
using System.Collections.Generic;
using UnityEditor.Search;
using UnityEngine;

public class CollectibleController : MonoBehaviour
{
    public GameObject ProgressManager;
    public string collectibleName;
    public Sprite collectibleSprite;
    public string collectibleDesc;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void OnMouseDown()
	{
		gameObject.GetComponent<Animator>().SetTrigger("collect");
	}

    public void ShowDetail()
    {
      ProgressManager.GetComponent<ProgressManager>().ShowDetail(collectibleSprite, collectibleName, collectibleDesc);  
    }

    public void Activate()
    {
        gameObject.GetComponent<Animator>().SetTrigger("activate");
    }
}
