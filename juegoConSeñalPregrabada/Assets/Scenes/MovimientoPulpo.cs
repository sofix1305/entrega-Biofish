using UnityEngine;

public class MovimientoPulpo : MonoBehaviour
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

        do
        {
            float xAzar = Random.Range(minX, maxX);
            float yAzar = Random.Range(minY, maxY);
            nuevaPos = new Vector3(xAzar, yAzar, transform.position.z);
            intentos++;

            if (pez == null || intentos > 100) break;

        } while (Vector2.Distance(nuevaPos, pez.transform.position) < distanciaMinimaAlPez);

        transform.position = nuevaPos;
    }

    void FixedUpdate()
    {
        if (Time.timeScale == 0f) return;

        // 1. Movemos usando la velocidad del Rigidbody (la forma correcta)
        rb.velocity = direccion * velocidadActual;

        // 2. REBOTE EN PAREDES (Basado en tu lógica original pero mejorado)
        Vector3 pos = transform.position;
        bool rebotePared = false;

        if (pos.x <= minX) { direccion.x = Mathf.Abs(direccion.x); rebotePared = true; }
        else if (pos.x >= maxX) { direccion.x = -Mathf.Abs(direccion.x); rebotePared = true; }

        if (pos.y <= minY) { direccion.y = Mathf.Abs(direccion.y); rebotePared = true; }
        else if (pos.y >= maxY) { direccion.y = -Mathf.Abs(direccion.y); rebotePared = true; }

        if (rebotePared)
        {
            // Empujamos un poquito hacia el centro para que no se "pegue" a la pared
            Vector2 haciaCentro = new Vector2(Mathf.Clamp(pos.x, minX + 0.1f, maxX - 0.1f),
                                              Mathf.Clamp(pos.y, minY + 0.1f, maxY - 0.1f));
            transform.position = haciaCentro;
            velocidadActual = fuerzaImpulso; // Le damos salida rápida
        }
    }



    private void OnCollisionEnter2D(Collision2D colision)
    {
        // --- LÓGICA DE REBOTE ---
        Vector2 puntoImpacto = colision.contacts[0].normal;
        direccion = Vector2.Reflect(direccion, puntoImpacto).normalized;
        velocidadActual = fuerzaImpulso;
    }
}