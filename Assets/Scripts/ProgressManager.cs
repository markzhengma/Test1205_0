using System;
using System.Collections;
using System.Collections.Generic;
using Microsoft.Unity.VisualStudio.Editor;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ProgressManager : MonoBehaviour
{
    public GameObject[] TargetList;
    public GameObject[] SceneList;
    public int currentTargetIndex = 0;
    public int maxTargetIndex = 3;
    public GameObject DetailPop;

    public UnityEngine.UI.Image DetailImage;
    public GameObject DetailName;
    public GameObject DetailDesc;


    // Ray ray;
	// RaycastHit hit;
    // Start is called before the first frame update
    void Start()
    {
        for(var i = 0; i < TargetList.Length; i ++)
            {
                if(i != currentTargetIndex)
                {
                    TargetList[i].SetActive(false);
                } else
                {
                    TargetList[i].SetActive(true);
                }
            }
    }

    // Update is called once per frame
    void Update()
    {
        // ray = Camera.main.ScreenPointToRay(Input.mousePosition);
		// if(Physics.Raycast(ray, out hit))
		// {
		// 	if(Input.GetMouseButtonDown(0))
		// 		print(hit.collider.name);
		// }
    }

    public void UpdateProgress()
    {
        if(currentTargetIndex >= 0 && currentTargetIndex < maxTargetIndex)
        {
            currentTargetIndex += 1;
            for(var i = 0; i < TargetList.Length; i ++)
            {
                if(i != currentTargetIndex)
                {
                    TargetList[i].SetActive(false);
                } else
                {
                    TargetList[i].SetActive(true);
                }
            }
        }
    }

    // public void EndScene()
    // {
    //     SceneList[currentTargetIndex].GetComponent<Animator>().SetTrigger("exit");
    // }

    // public void ActivateScene()
    // {
    //     TargetList[currentTargetIndex].GetComponent<SceneManager>().ActivateScene();
    // }
    // public void DeactivateScene()
    // {
    //     TargetList[currentTargetIndex].GetComponent<SceneManager>().DeactivateScene();
    // }

    public void ShowDetail(Sprite image, string name, string desc)
    {
        DetailPop.SetActive(true);
        
        DetailImage.sprite = image;
        DetailName.GetComponent<TextMeshProUGUI>().text = name;
        DetailDesc.GetComponent<TextMeshProUGUI>().text = desc;
    }

    public void ActivateCurrentTarget()
    {
        TargetList[currentTargetIndex].GetComponent<TargetController>().ActivateTarget();
    }

    public void DeacctivateCurrentTarget()
    {
        TargetList[currentTargetIndex].GetComponent<TargetController>().DeactivateTarget();
        DetailPop.SetActive(false);
    }
}
