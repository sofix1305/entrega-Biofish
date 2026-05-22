using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class EfectoFloteNivelUno : MonoBehaviour
{
    // Ajustes para personalizar el movimiento
    public float velocidadMovimiento = 4f; // Qué tan rápido sube y baja
    public float amplitudMovimiento = 0.6f; // Qué tan arriba y abajo llega

    // Guardamos la posición inicial para que no se "escape"
    private Vector3 posicionInicial;

    void Start()
    {
        // Al empezar, guardamos dónde está la palabra
        posicionInicial = transform.position;
    }

    void Update()
    {
        // Calculamos la nueva posición Y usando la función matemática Sin
        // Time.time es el tiempo que lleva el juego corriendo, esto hace que avance la onda
        float nuevaY = posicionInicial.y + Mathf.Sin(Time.time * velocidadMovimiento) * amplitudMovimiento;

        // Aplicamos la nueva posición, manteniendo la X y la Z originales
        transform.position = new Vector3(posicionInicial.x, nuevaY, posicionInicial.z);

        transform.Rotate(new Vector3(0, 0, Mathf.Sin(Time.time) * 0.1f));

        transform.Rotate(new Vector3(0, 0, Mathf.Sin(Time.time) * 0.1f));
    }
    
}
