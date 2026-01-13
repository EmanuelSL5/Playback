using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Trampa : MonoBehaviour
{
    // "virtual" significa que las clases hijas pueden cambiar cómo funciona esto
    protected virtual void OnTriggerEnter(Collider other)
    {
        // Si lo que toca la trampa es el Jugador...
        if (other.CompareTag("Player"))
        {
            Debug.Log("¡El jugador pisó una trampa!");
            ActivarEfecto();
        }
    }

    // Esta función está vacía aquí, pero las hijas la rellenarán
    protected virtual void ActivarEfecto()
    {
        // Por defecto no hace nada, solo avisa
        Debug.Log("Efecto genérico activado");
    }
}
