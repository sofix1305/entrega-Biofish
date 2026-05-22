using UnityEngine;

public class MovimientoCertificado : MonoBehaviour
{
    public float amplitud = 40f; 
    public float velocidad = 2f;
    
    private RectTransform rect;
    private Vector2 posOriginal;
    private bool inicializado = false;

    void OnEnable() // Se ejecuta cada vez que el objeto se activa
    {
        rect = GetComponent<RectTransform>();
        if (rect != null)
        {
            posOriginal = rect.anchoredPosition;
            inicializado = true;
        }
    }

    void Update()
    {
        if (!inicializado || rect == null) return;

        // Usamos unscaledTime para ignorar cualquier pausa del juego
        // Mathf.Sin genera el vaivén infinito
        float valorSeno = Mathf.Sin(Time.unscaledTime * velocidad);
        float nuevaY = posOriginal.y + (valorSeno * amplitud);

        rect.anchoredPosition = new Vector2(posOriginal.x, nuevaY);
    }
}