using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SwordEffectController : MonoBehaviour
{
    public GameObject iceEffect;       
    public GameObject lightningEffect; 

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Alpha1) || Input.GetKeyDown(KeyCode.Keypad1)) // Клавіша 1
        {
            ToggleEffect(lightningEffect);
        }

        if (Input.GetKeyDown(KeyCode.Alpha2) || Input.GetKeyDown(KeyCode.Keypad2)) // Клавіша 2
        {
            ToggleEffect(iceEffect);
        }
    }

    // Метод для зміни стану
    public void ToggleEffect(GameObject effect)
    {
        if (effect != null)
        {
            bool isActive = effect.activeSelf;
            effect.SetActive(!isActive);
        }
    }
}
