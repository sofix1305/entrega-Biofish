using UnityEngine;
using System.Collections.Generic; // Esto suele estar ya
using TMPro; // <--- Importante para leer el texto
using UnityEngine.UI; // <--- AÑADE ESTA LÍNEA AQUÍ para controlar el color del fondo

// este script es capaz de mover al pez, detectar palabras por proximidad,
// cambiarles el color y recogerlas solo al pulsar ENTER (Co-contracción).
// ¡También detecta medusas para el Game Over!

public class MovimientoPez : MonoBehaviour
{
    [Header("Ajustes de Movimiento")]
    public float velocidad = 5f;
    public SpriteRenderer fondo; // SpriteRenderer para leer sus bordes
    public float margen = 0.3f; // Para que el pez no toque el borde exacto
    
    [Header("Ajustes de Selección (Mioeléctrico)")]
    // Colores para dar feedback visual al usuario
    public Color colorSeleccionado = Color.yellow; // Amarillo brillante al apuntar
    private Color colorOriginal; // Para guardar el color que tenía el fondo
    private GameObject palabraCercana; // La palabra que estamos tocando ahora mismo

    [Header("Referencias")]
    public LogicaJuego cerebro;

    private Rigidbody2D rb;
    private Vector3 escalaOriginal;
    private float minX, maxX, minY, maxY;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        escalaOriginal = transform.localScale;

        // Calculamos los límites basados en el fondo importado
        if (fondo != null)
        {
            Bounds limites = fondo.bounds;
            minX = limites.min.x + margen;
            maxX = limites.max.x - margen;
            minY = limites.min.y + margen;
            maxY = limites.max.y - margen;
        }
    }

    void Update()
    {
        // --- LÓGICA DE RECOGIDA (Co-contracción) ---

        // Si pulsamos ENTER (o Intro del teclado numérico) Y tenemos una palabra "apuntada"
        // Y el juego no está pausado (Time.timeScale > 0)
        if ((Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter)) && Time.timeScale > 0f) 
        {
            if (palabraCercana != null) 
            {
                RecogerPalabraConfirmada();
            }
        }
    }

    void FixedUpdate() // Mejor usar FixedUpdate para cosas de Rigidbody
    {
        float horizontal = Input.GetAxisRaw("Horizontal");
        float vertical = Input.GetAxisRaw("Vertical");

        rb.velocity = new Vector2(horizontal, vertical).normalized * velocidad;

        // Girar el pez 
        if (horizontal > 0) transform.localScale = new Vector3(-Mathf.Abs(escalaOriginal.x), escalaOriginal.y, escalaOriginal.z);
        if (horizontal < 0) transform.localScale = new Vector3(Mathf.Abs(escalaOriginal.x), escalaOriginal.y, escalaOriginal.z);
    }

    void LateUpdate()
    {
        // Limitar la posición para que NO pueda salir del fondo
        Vector3 pos = transform.position;
        pos.x = Mathf.Clamp(pos.x, minX, maxX);
        pos.y = Mathf.Clamp(pos.y, minY, maxY);
        transform.position = pos;
    }

    // --- FUNCIONES DE DETECCIÓN (Fusión y Orden) ---

    // Esta función unificada gestiona todas las entradas en triggers (palabras y medusas)
    void OnTriggerEnter2D(Collider2D otro) 
    {
        // 1. --- DETECTAR MEDUSA (GAME OVER) ---
        // Si tocamos algo con el Tag "Enemigo"
        if (otro.CompareTag("Enemigo"))
        {
            cerebro.FinalizarJuego();
            return; // Importante: salimos de la función inmediatamente, no hay feedback de color.
        }

        // 2. --- DETECTAR PALABRA (FEEDBACK VISUAL ON) ---
        // Si tocamos algo con el Tag "Palabra" y no estamos apuntando a otra ya
        if (otro.CompareTag("Palabra") && palabraCercana == null) 
        {
            palabraCercana = otro.gameObject;
            
            // Buscamos la Imagen de fondo de la palabra para cambiarle el color
            Image imagenFondo = otro.GetComponentInChildren<Image>();
            if (imagenFondo != null) 
            {
                colorOriginal = imagenFondo.color; // Guardamos su color (ej: azul)
                imagenFondo.color = colorSeleccionado; // Le ponemos el amarillo
            }
            
            Debug.Log("Encima de: " + palabraCercana.name + ". ¡Esperando co-contracción!");
        }
    }

    // Esta función gestiona cuando nos alejamos de un trigger (solo nos importa para palabras)
    void OnTriggerExit2D(Collider2D otro)
    {
        // --- FEEDBACK VISUAL OFF ---
        // Si nos alejamos de la palabra que teníamos seleccionada
        if (otro.CompareTag("Palabra") && palabraCercana == otro.gameObject) 
        {
            // Al alejarnos, devolvemos su color original al fondo
            Image imagenFondo = otro.GetComponentInChildren<Image>();
            if (imagenFondo != null) 
            {
                imagenFondo.color = colorOriginal;
            }
            
            // Limpiamos la variable de "apuntado"
            palabraCercana = null;
            Debug.Log("Te has alejado de la palabra.");
        }
    }

    // --- FUNCIÓN DE ACCIÓN ---

    // Función que se ejecuta al pulsar Enter con una palabra seleccionada
    void RecogerPalabraConfirmada() 
{
    // 1. Verificamos que realmente hay una palabra cerca para evitar errores
    if (palabraCercana == null) return;

    // 2. Buscamos el fondo (Image) y el texto (TextMeshPro)
    Image fondoPalabra = palabraCercana.GetComponentInChildren<Image>();
    TextMeshProUGUI textoComp = palabraCercana.GetComponentInChildren<TextMeshProUGUI>();

    // 3. Cambiamos los colores para dar feedback visual al paciente
    if (fondoPalabra != null) 
    {
        fondoPalabra.color = Color.green; // Fondo verde
    }

    if (textoComp != null)
    {
        textoComp.color = Color.white; // Letras blancas para que contrasten
        
        // 4. Avisamos al cerebro (Manager) para que sume puntos y llene el crucigrama
        string textoRecogido = textoComp.text;
        cerebro.GanarPalabra(textoRecogido);
    }

    // 5. EFECTO: No la borramos de golpe, esperamos 2 segundos 
    // para que el ojo del usuario vea el color verde del éxito.
    GameObject palabraADestruir = palabraCercana; 
    Destroy(palabraADestruir, 2f);

    // 6. Limpiamos la variable inmediatamente para que no intente cogerla dos veces
    palabraCercana = null;
}
    

    
}