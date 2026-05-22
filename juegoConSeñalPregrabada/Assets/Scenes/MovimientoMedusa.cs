using UnityEngine;

public class MovimientoMedusa : MonoBehaviour
{
    [Header("Configuración de Movimiento")]
    public float velocidadBase = 2f;
    public float fuerzaImpulso = 4f; // Velocidad extra durante el "tirón"
    public float frecuenciaImpulso = 2f; // Cada cuántos segundos da un tirón
    public float probabilidadCambioRumbo = 0.2f; // 20% de probabilidad de cambiar de rumbo al dar un tirón

    [Header("Referencias y Límites")]
    public SpriteRenderer fondo; // Arrastra el fondo aquí
    public float margen = 0.5f;
    public float distanciaMinimaAlPez = 4f; // Distancia de seguridad al nacer

    private Vector2 direccion;
    private float minX, maxX, minY, maxY;
    private float velocidadActual;
    private float cronometroImpulso;
    private Rigidbody2D rb; // Necesario para moverla con físicas suaves

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        
        // Desactivamos la gravedad para que no se caiga
        if (rb != null) rb.gravityScale = 0f; 

        // 1. Calculamos los límites del acuario
        if (fondo != null)
        {
            Bounds limites = fondo.bounds;
            minX = limites.min.x + margen;
            maxX = limites.max.x - margen;
            minY = limites.min.y + margen;
            maxY = limites.max.y - margen;
        }

        // 2. Aparecer LEJOS del pez
        PosicionarLejosDelPez();

        // 3. Dirección inicial aleatoria y velocidad inicial
        CambiarRumboAleatorio();
        velocidadActual = velocidadBase;
        cronometroImpulso = frecuenciaImpulso;
    }

    void Update()
    {
        // No hacemos nada si el juego está en Game Over
        if (Time.timeScale == 0f) return;

        // 4. --- SISTEMA DE IMPULSOS (Errático) ---
        cronometroImpulso -= Time.deltaTime;

        if (cronometroImpulso <= 0f)
        {
            // ¡Damos un tirón! Subimos la velocidad de golpe
            velocidadActual = fuerzaImpulso;
            cronometroImpulso = frecuenciaImpulso;

            // Decidimos aleatoriamente si cambiamos de rumbo en este tirón
            if (Random.value < probabilidadCambioRumbo)
            {
                CambiarRumboAleatorio();
            }
        }

        // Desaceleración suave (volvemos poco a poco a la velocidad base)
        velocidadActual = Mathf.Lerp(velocidadActual, velocidadBase, Time.deltaTime * 2f);
    }

    void FixedUpdate()
{
    if (Time.timeScale == 0f) return;

    rb.velocity = direccion * velocidadActual;

    Vector3 pos = transform.position;
    bool haRebotado = false;

    // Margen de seguridad extra para despegarla del borde
    float separacionSeguridad = 0.1f; 

    // Rebotar en bordes horizontales
    if (pos.x <= minX)
    {
        direccion.x = Mathf.Abs(direccion.x); // Obligamos a ir a la derecha
        pos.x = minX + separacionSeguridad;   // La empujamos un poco hacia adentro
        haRebotado = true;
    }
    else if (pos.x >= maxX)
    {
        direccion.x = -Mathf.Abs(direccion.x); // Obligamos a ir a la izquierda
        pos.x = maxX - separacionSeguridad;    // La empujamos un poco hacia adentro
        haRebotado = true;
    }

    // Rebotar en bordes verticales
    if (pos.y <= minY)
    {
        direccion.y = Mathf.Abs(direccion.y); // Obligamos a ir hacia arriba
        pos.y = minY + separacionSeguridad;
        haRebotado = true;
    }
    else if (pos.y >= maxY)
    {
        direccion.y = -Mathf.Abs(direccion.y); // Obligamos a ir hacia abajo
        pos.y = maxY - separacionSeguridad;
        haRebotado = true;
    }

    if (haRebotado)
    {
        transform.position = pos;
        velocidadActual *= 0.9f; 
    }
}

    void CambiarRumboAleatorio()
    {
        float anguloAlAzar = Random.Range(0, 360) * Mathf.Deg2Rad;
        direccion = new Vector2(Mathf.Cos(anguloAlAzar), Mathf.Sin(anguloAlAzar));
    }

    void PosicionarLejosDelPez()
    {
        GameObject pez = GameObject.FindGameObjectWithTag("Player");
        Vector3 nuevaPos = transform.position;
        int intentos = 0;

        do {
            float xAzar = Random.Range(minX, maxX);
            float yAzar = Random.Range(minY, maxY);
            nuevaPos = new Vector3(xAzar, yAzar, transform.position.z);
            intentos++;
            
            if (pez == null || intentos > 100) break;

        } while (Vector2.Distance(nuevaPos, pez.transform.position) < distanciaMinimaAlPez);

        transform.position = nuevaPos;
    }
}