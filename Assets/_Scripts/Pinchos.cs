using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

// AQUÍ ESTÁ LA MAGIA: Cambiamos "MonoBehaviour" por "Trampa"
public class Pinchos : Trampa
{
    // Sobrescribimos la función del padre
    protected override void ActivarEfecto()
    {
        Debug.Log("¡Pinchado! Reiniciando nivel...");

        // Reinicia la escena actual
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
