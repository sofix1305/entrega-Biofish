using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement; // Necesario para reiniciar niveles


public class LogicaJuego : MonoBehaviour
{
    [Header("Panel de Puntos")]
    public TextMeshProUGUI textoPuntos; 
    private int puntosTotales = 0;

    [Header("Mensajes Centrales")]
    public TextMeshProUGUI textoCentral; 
    public float tiempoDeGracia = 0.5f; 

    [Header("Configuración del Nivel")]
    public LetraCrucigrama[] todasLasLetras; 
    public int palabrasObjetivo = 2; 
    private int palabrasRecogidasYa = 0;

    [Header("Paneles de Estado")]
    public GameObject panelVictoria; 

    public GameObject panelGameOver; // El nuevo panel de perder

    

    void Start()
    {
        // 1. Asegurar que el juego no esté pausado y que el panel esté oculto
        Time.timeScale = 1f;
        if(panelVictoria != null) panelVictoria.SetActive(false);
        
        // 2. Resetear contadores
        puntosTotales = 0;
        palabrasRecogidasYa = 0;

        // 3. Limpiar y poner al día la pantalla por primera vez
        if(textoCentral != null) textoCentral.text = ""; 
        ActualizarInterfaz(); 
    }

    // --- FUNCIÓN DE REFRESCO (La que pedías) ---
    void ActualizarInterfaz()
    {
        if(textoPuntos != null) 
        {
            textoPuntos.text = "SCORE: " + puntosTotales;
        }
    }

    public void GanarPalabra(string nombreRecogida)
    {
        // A. Lógica de datos
        puntosTotales += 10;
        palabrasRecogidasYa++; 
        
        // B. Refrescar lo que el usuario VE
        ActualizarInterfaz();
        ActualizarCrucigrama(nombreRecogida);

        // C. Feedback visual central
        if(textoCentral != null)
        {
            textoCentral.text = "¡Has encontrado " + nombreRecogida + "!";
            textoCentral.color = Color.white;
            Invoke("LimpiarTextoCentral", 2f);
        }

        // D. Comprobar si ha terminado el nivel
        if (palabrasRecogidasYa >= palabrasObjetivo)
        {
            TerminarNivel();
        }
    }

    void TerminarNivel()
    {
        if(panelVictoria != null)
        {
            panelVictoria.SetActive(true);
            Time.timeScale = 0f; // Pausamos para que el pez no nade más
        }
    }

    // --- LÓGICA DEL CRUCIGRAMA ---
    void ActualizarCrucigrama(string nombre)
    {
        foreach (LetraCrucigrama letra in todasLasLetras)
        {
            if (letra != null) letra.ComprobarActivacion(nombre);
        }
    }

    void LimpiarTextoCentral()
    {
        if(Time.timeScale > 0 && textoCentral != null)
        {
            textoCentral.text = "";
        }
    }

    // --- ACCIONES DE BOTONES (Para el panel de victoria) ---
    public void ReiniciarNivel()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name); //pregunta a unity en q nivel estamos y lo vuelve a cargar
    }

    public void FinalizarJuego()
    {
        if (Time.timeSinceLevelLoad < tiempoDeGracia) return;

        Time.timeScale = 0f; 
        if(panelGameOver != null) panelGameOver.SetActive(true); // ¡Encendemos el panel!

    }

    public void IrASiguienteNivel() //código para botón siguiente nivel
{
    
    // 1. Averiguamos en qué número de escena estamos ahora
    int indiceEscenaActual = SceneManager.GetActiveScene().buildIndex;
    
    // 2. Calculamos el número de la siguiente escena
    int siguienteEscena = indiceEscenaActual + 1;

    // 3. Comprobamos si esa escena existe en el Build Settings
    if (siguienteEscena < SceneManager.sceneCountInBuildSettings)
    {
        // Si existe, la cargamos. Unity resetea el tiempo y la pantalla solo.
        SceneManager.LoadScene(siguienteEscena);
    }
    else
    {
        
        // Si no hay más niveles, avisamos por consola
        Debug.Log("¡Felicidades! No hay más niveles configurados.");
        if(textoCentral != null) textoCentral.text = "¡JUEGO COMPLETADO!";
    }

}

}