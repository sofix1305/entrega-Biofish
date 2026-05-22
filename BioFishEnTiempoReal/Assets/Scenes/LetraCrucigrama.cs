using UnityEngine;
using TMPro;

public class LetraCrucigrama : MonoBehaviour
{
    [Header("Configuración")]
    public string palabra1; // Ejemplo: CORAL
    public string palabra2; // Ejemplo: ALGA (Solo si se cruza)
    
    private TextMeshProUGUI textoLetra;

    void Awake()
    {
        // Buscamos el texto que tiene la letra (A, B, C...)
        textoLetra = GetComponentInChildren<TextMeshProUGUI>();
        
        // Al empezar, ocultamos la letra
        if (textoLetra != null) 
            textoLetra.enabled = false; 
    }

    // El Manager llamará a esto cada vez que el pez coja algo
    public void ComprobarActivacion(string nombreRecogido)
    {
        // Si lo que el pez cogió coincide con mis palabras...
        if (nombreRecogido.ToUpper() == palabra1.ToUpper() || 
            nombreRecogido.ToUpper() == palabra2.ToUpper())
        {
            if (textoLetra != null) 
                textoLetra.enabled = true; // ¡Mostramos la letra!
        }
    }
}