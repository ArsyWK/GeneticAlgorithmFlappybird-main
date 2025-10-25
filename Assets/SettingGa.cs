using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class SettingGa : MonoBehaviour,IPointerEnterHandler,IPointerExitHandler
{
    public GameObject Setting;
    public void OnPointerEnter(PointerEventData pointerEvent)
    { 

    }
    public void OnPointerExit(PointerEventData pointerEvent)
    { 

    }
    public void OpenSetting()
    {
        Setting.SetActive(true);
    }
}
