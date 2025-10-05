using System;
using UnityEngine;
using UnityEngine.EventSystems;

public class EventSystemChecker : MonoBehaviour
{
    // Use this for initialization
    void Awake()
    {
        if (!FindObjectOfType<EventSystem>())
        {
            // Membuat GameObject baru bernama "EventSystem"
            GameObject obj = new GameObject("EventSystem");
            // Menambahkan komponen EventSystem
            obj.AddComponent<EventSystem>();
            // Menambahkan komponen StandaloneInputModule tanpa properti forceModuleActive
            obj.AddComponent<StandaloneInputModule>();
        }
    }
}
