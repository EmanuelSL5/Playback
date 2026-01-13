using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GhostRunner : MonoBehaviour
{
    [Header("Configuración de Ruta")]
    public Transform[] waypoints; // Arrastra aquí tus puntos A, B, C
    public float velocidad = 5f;
    public float distanciaMinima = 0.1f;

    private int indiceActual = 0;

    void Update()
    {
        // Si no hay puntos configurados, no hacemos nada
        if (waypoints.Length == 0) return;

        // 1. Identificar hacia dónde vamos
        Transform objetivo = waypoints[indiceActual];

        // 2. Movernos hacia allí
        transform.position = Vector3.MoveTowards(transform.position, objetivo.position, velocidad * Time.deltaTime);

        // 3. Mirar hacia el objetivo
        transform.LookAt(objetivo);

        // 4. Chequear si llegamos
        if (Vector3.Distance(transform.position, objetivo.position) < distanciaMinima)
        {
            // Pasamos al siguiente punto (el % hace que vuelva al 0 cuando llega al final)
            indiceActual = (indiceActual + 1) % waypoints.Length;
        }
    }
}
