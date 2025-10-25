using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UIElements;
using UnityEngine.UI;

public class button : MonoBehaviour
{
    public GameObject settingPanel;
   

    void Start()
    {
        settingPanel.SetActive(false);       
    }

    public void Onclick()
    {
        settingPanel.SetActive(true);

    }
    
}
