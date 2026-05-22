using System;
using System.Net;
using System.Net.Sockets;
using System.Text;
using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;
using UnityEngine.EventSystems;
using UnityEngine.UI; //Permite usar botones de Unity (Button)

/// <summary>
/// Script unificado: lógica del juego + recepción TCP desde MATLAB.
/// El juego se congela en Start() hasta que MATLAB se conecte.
/// Una vez conectado, todo funciona con normalidad.
///
/// Comandos esperados desde MATLAB:
///   "LEFT"  → mover el pez a la izquierda (continuo)
///   "RIGHT" → mover el pez a la derecha   (continuo)
///   "GRAB"  → coger la palabra que toca el pez
///   "STOP"  → detener el movimiento
/// </summary>
public class JuegoConTCP : MonoBehaviour
{
    // =========================================================
    //  CONFIGURACIÓN TCP
    // =========================================================
    [Header("Configuración TCP")]
    public int puertoTCP = 55010;

    // =========================================================
    //  MOVIMIENTO DEL PEZ
    // =========================================================
    [Header("Movimiento")]
    public float speed = 5f;
    public float stepSize = 1f; // distancia fija por comando recibido
    // =========================================================
    //  PANEL DE PUNTOS
    // =========================================================
    [Header("Panel de Puntos")]
    public TextMeshProUGUI textoPuntos;
    private int puntosTotales = 0;

    // =========================================================
    //  MENSAJES CENTRALES
    // =========================================================
    [Header("Mensajes Centrales")]
    public TextMeshProUGUI textoCentral;
    public float tiempoDeGracia = 0.5f;

    // =========================================================
    //  CONFIGURACIÓN DEL NIVEL
    // =========================================================
    [Header("Configuración del Nivel")]
    public LetraCrucigrama[] todasLasLetras;
    public int palabrasObjetivo = 2;
    private int palabrasRecogidasYa = 0;

    // =========================================================
    //  PANELES DE ESTADO
    // =========================================================
    [Header("Paneles de Estado")]
    public GameObject panelVictoria;
    public GameObject panelMedusa; // Panel específico medusa
    public GameObject panelTiburon; // Panel específico tiburón
    public GameObject panelPulpo;   // Panel específico pulpo (Nivel 3)

    // =========================================================
    //  control DE menu
    // =========================================================
    private bool enMenu = false; // si está en false estamos en la modo juego (el pez se mueve) 
                                 // si esta en true estamos en modo menu (para controlar botones paneles)
    private Button[] botonesMenu; //Guarda todos los botones del panel activo (ej: cuando se gana el 
                                  // nivel tendrá 2 botones pq aparece el de "repetir nivel" y de "siguiente nivel")
    private int botonSeleccionado = 0; // es el indice del boton en el que nos encontramos --> 0: repetir; 1: siguiente)

    // =========================================================
    //  ESTADO INTERNO
    // =========================================================
    private TcpListener server;
    private TcpClient client;
    private NetworkStream stream;

    private string comandoActual = "";
    private GameObject palabraActual = null;

    // =========================================================
    //  UNITY - START
    // =========================================================
    void Start()
    {
        // -- Inicializar juego --
        Time.timeScale = 1f;
        if (panelVictoria != null) panelVictoria.SetActive(false);
        if (panelMedusa != null) panelMedusa.SetActive(false);
        if (panelTiburon != null) panelTiburon.SetActive(false);
        if (panelPulpo != null) panelPulpo.SetActive(false);

        puntosTotales       = 0;
        palabrasRecogidasYa = 0;

        if (textoCentral != null) textoCentral.text = "";
        ActualizarInterfaz();

        // -- TCP: arrancar servidor y esperar MATLAB --
        // (Unity se congela aqui hasta que MATLAB se conecte)
        server = new TcpListener(IPAddress.Parse("127.0.0.1"), puertoTCP);

        // 2. LA LLAVE MAESTRA: Añade esta línea justo AQUÍ
        // Permite que Unity "robe" el puerto si quedó mal cerrado antes
        server.Server.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.ReuseAddress, true);


        server.Start();
        Debug.Log("Esperando conexion de MATLAB en puerto " + puertoTCP + "...");

        
    }

    // =========================================================
    //  UNITY - UPDATE
    // =========================================================
    void Update()
    {
        if (server != null && server.Pending() && client == null) //server.pending() pregunta si hay alguien intentando conectarse 
                                                                // si da true es matlab que se esta conectando si no nadie nuevo se esta conectando
                                                                // client==null mira si ya hay una conexion ya hecha
                                                                // si ambas cosas se cumplen 
            {
                client = server.AcceptTcpClient(); //unity acepta la coneccion de matlab y crea un stream
                stream = client.GetStream();
                Debug.Log("MATLAB conectado!");
            }
        //si enMenu==true, es decir si estamos en modo menu se usa el metodo que controla los botones
        if (enMenu)
        {
            LeerComandosMenu();
            return;
        }

        // 1. Leer comando de MATLAB si hay datos disponibles
        if (stream != null && stream.DataAvailable)
        {
            byte[] buffer = new byte[1024];
            int bytesLeidos = stream.Read(buffer, 0, buffer.Length);
            string mensaje = Encoding.UTF8.GetString(buffer, 0, bytesLeidos).Trim().ToUpper();

            string[] lineas = mensaje.Split('\n');
            foreach (string linea in lineas)
            {
                string cmd = linea.Trim();
                if (string.IsNullOrEmpty(cmd)) continue;

                Debug.Log("Comando recibido: " + cmd);

                // Movimiento discreto: un paso fijo por comando
                switch (cmd)
                {
                    case "LEFT":
                        transform.Translate(Vector3.left  * stepSize);
                        break;
                    case "RIGHT":
                        transform.Translate(Vector3.right * stepSize);
                        break;
                    case "UP":
                        transform.Translate(Vector3.up    * stepSize);
                        break;
                    case "DOWN":
                        transform.Translate(Vector3.down  * stepSize);
                        break;
                    case "GRAB":
                        comandoActual = "GRAB"; // lo procesa LateUpdate
                        break;
                }
            }
        }
    }

    // =========================================================
    //  UNITY - LATE UPDATE (accion GRAB)
    // =========================================================
    void LateUpdate()
    {
        if (comandoActual == "GRAB")
        {
            if (palabraActual != null)
            {
                string nombrePalabra = palabraActual.name;
                Debug.Log("COGER PALABRA: " + nombrePalabra);
                GanarPalabra(nombrePalabra);
                Destroy(palabraActual);
                palabraActual = null;
            }
            else
            {
                Debug.Log("GRAB recibido pero no hay palabra bajo el pez.");
            }

            comandoActual = ""; // evitar que se repita
        }
    }

    // =========================================================
    //  LOGICA DEL JUEGO
    // =========================================================

    void LeerComandosMenu()
    {
        if (stream != null && stream.DataAvailable) //comprueba si hay datos
        {
            //convierte lo que llega por TCP en texto
            byte[] buffer = new byte[1024];
            int bytesLeidos = stream.Read(buffer, 0, buffer.Length);
            string mensaje = Encoding.UTF8.GetString(buffer, 0, bytesLeidos).Trim().ToUpper();

            //divide por lineas
            string[] lineas = mensaje.Split('\n');

            //procesa cada comando
            foreach (string linea in lineas)
            {
                string cmd = linea.Trim();

                switch (cmd)
                {
                    case "LEFT":
                        botonSeleccionado--; //cambia de boton hacia la izq
                        if (botonSeleccionado < 0) {//Si te sales por la izquierda → apareces en el último
                            botonSeleccionado = botonesMenu.Length - 1; 
                        }
                        ResaltarBoton();
                        break;

                    case "RIGHT":
                        botonSeleccionado++; //cambia de boton hacia la dx
                        if (botonSeleccionado >= botonesMenu.Length) { //Si te sales por la dx → apareces en el primero
                            //botonSeleccionado = botonesMenu.Length - 1;
                            botonSeleccionado = 0;
                        }
                        ResaltarBoton();
                        break;

                    case "GRAB":
                        botonesMenu[botonSeleccionado].onClick.Invoke(); //ejecuta el boton seleccionado (Invoke() es como hacer click con el raton)
                        break;
                }
            }
        }
    }


    // se ejecuta cuando aparece un panel 
    void ActivarMenu(GameObject panel)
    {
        enMenu = true; //se pasa a modo menu 
        botonesMenu = panel.GetComponentsInChildren<Button>(); //busca todos los botones dentro del panel
        botonSeleccionado = 0; //selecciona el primer boton 
        ResaltarBoton(); //lo pinta en amarillo
    }

    //pinta el botón seleccionado en amarillo
    void ResaltarBoton()
    {
        if (botonesMenu == null || botonesMenu.Length == 0) return;

        // Selección real en Unity
        EventSystem.current.SetSelectedGameObject(null);
        EventSystem.current.SetSelectedGameObject(botonesMenu[botonSeleccionado].gameObject);

        // Colores visibles
        for (int i = 0; i < botonesMenu.Length; i++)
        {
            ColorBlock colors = botonesMenu[i].colors;

            if (i == botonSeleccionado)
            {
                colors.normalColor = Color.white;
                colors.highlightedColor = Color.yellow;
                colors.selectedColor = Color.yellow;
            }
            else
            {
                colors.normalColor = Color.white;
                colors.highlightedColor = Color.white;
                colors.selectedColor = Color.white;
            }

            botonesMenu[i].colors = colors;
        }
    }

    public void GanarPalabra(string nombreRecogida)
    {
        puntosTotales += 10;
        palabrasRecogidasYa++;

        ActualizarInterfaz();
        ActualizarCrucigrama(nombreRecogida);

        if (textoCentral != null)
        {
            textoCentral.text  = "Has encontrado " + nombreRecogida + "!";
            textoCentral.color = Color.white;
            Invoke("LimpiarTextoCentral", 2f);
        }

        if (palabrasRecogidasYa >= palabrasObjetivo){

            TerminarNivel();
        }

            
    }

    void TerminarNivel()
    {
        // Limpiamos el texto central manualmente antes de pausar
        if (textoCentral!=null){
            textoCentral.text= "";
        }

        if (panelVictoria != null)
        {
            panelVictoria.SetActive(true);
            Time.timeScale = 0f;
            ActivarMenu(panelVictoria); // activa el modo menu
        }
    }

    void ActualizarInterfaz()
    {
        if (textoPuntos != null)
            textoPuntos.text = "SCORE: " + puntosTotales;
    }

    void ActualizarCrucigrama(string nombre)
    {
        foreach (LetraCrucigrama letra in todasLasLetras)
        {
            if (letra != null) letra.ComprobarActivacion(nombre);
        }
    }

    void LimpiarTextoCentral()
    {
        if (Time.timeScale > 0 && textoCentral != null)
            textoCentral.text = "";
    }

    // =========================================================
    //  BOTONES DE LOS PANELES
    // =========================================================

    public void ReiniciarNivel()
    {
        puntosTotales = 0;
        palabrasRecogidasYa = 0;

        enMenu = false;
        botonesMenu = null;
        botonSeleccionado = 0;

        Time.timeScale = 1f;

        if (panelVictoria != null) panelVictoria.SetActive(false);
        if (panelMedusa != null) panelMedusa.SetActive(false);
        if (panelTiburon != null) panelTiburon.SetActive(false);
        if (panelPulpo != null) panelPulpo.SetActive(false);

        transform.position = Vector3.zero;

        if (textoCentral != null)
            textoCentral.text = "";
    }

    public void FinalizarJuego()
    {
        if (Time.timeSinceLevelLoad < tiempoDeGracia) return;
        Time.timeScale = 0f;
        
    }

    public void IrASiguienteNivel()
    {
        int indiceEscenaActual = SceneManager.GetActiveScene().buildIndex;
        int siguienteEscena    = indiceEscenaActual + 1;

        if (siguienteEscena < SceneManager.sceneCountInBuildSettings)
        {
            SceneManager.LoadScene(siguienteEscena);
        }
        else
        {
            Debug.Log("Felicidades! No hay mas niveles configurados.");
            if (textoCentral != null) textoCentral.text = "JUEGO COMPLETADO!";
        }
    }

    // =========================================================
    //  DETECCION DE COLISIONES 2D
    // =========================================================

    void OnTriggerEnter2D(Collider2D other)
    {

        if (other.CompareTag("Enemigo"))
        {
            FinalizarJuego();
            string nombreEnemigo = other.name.ToLower().Trim();

            // 1. Primero comprobamos el tiburón
            if (nombreEnemigo.Contains("tiburon") || nombreEnemigo.Contains("shark"))
            {
                panelTiburon.SetActive(true);
                panelMedusa.SetActive(false); // Por si acaso, nos aseguramos de que el otro esté apagado
                ActivarMenu(panelTiburon);
            }
            // 2. Si NO es tiburón, comprobamos si es medusa
            else if (nombreEnemigo.Contains("medusa"))
            {
                panelMedusa.SetActive(true);
                panelTiburon.SetActive(false); // Nos aseguramos de que el del tiburón esté apagado
                ActivarMenu(panelMedusa); 
            }
            // 3. Si no es ninguno de los anteriores, miramos el pulpo
            else if (nombreEnemigo.Contains("pulpo"))
            {
                panelPulpo.SetActive(true);
                ActivarMenu(panelPulpo);
            }
        }

        if (other.CompareTag("Palabra"))
        {
            palabraActual = other.gameObject;
        }
        
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Palabra") && palabraActual == other.gameObject)
            palabraActual = null;
    }

    // =========================================================
    //  LIMPIEZA AL SALIR
    // =========================================================

    private void OnDisable() // Se ejecuta al reiniciar escena o desactivar el objeto
    {
        CerrarConexiones();
    }

    private void OnApplicationQuit() // Se ejecuta al cerrar Unity
    {
        CerrarConexiones();
    }

    void CerrarConexiones()
    {
        try {
            if (stream != null) stream.Close();
            if (client != null) client.Close();
            if (server != null) server.Stop();
            Debug.Log("Puerto liberado con éxito.");
        } catch (Exception e) {
            Debug.Log("Error al cerrar: " + e.Message);
        }
    }
    /*
    void OnApplicationQuit()
    {
        stream?.Close();
        client?.Close();
        server?.Stop();
    }
    */
}
