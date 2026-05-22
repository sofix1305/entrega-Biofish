using System;
using System.Net;
using System.Net.Sockets;
using System.Text;
using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement; // Necesario para reiniciar niveles


public class TCPReceiver : MonoBehaviour
{
    TcpListener server;
    TcpClient client;
    NetworkStream stream;

    string data;
    string currentCommand = "";

    public float speed = 5f;

    // 🔴 Referencia a la lógica del juego
    public LogicaJuego logicaJuego;

    // 🔴 Palabra que está tocando el pez
    GameObject palabraActual = null;

    void Start()
    {
        server = new TcpListener(IPAddress.Parse("127.0.0.1"), 55010);
        server.Start();

        Debug.Log("Esperando conexión de MATLAB...");

        client = server.AcceptTcpClient();
        stream = client.GetStream();

        Debug.Log("Conectado con MATLAB");

        // 🔴 Buscar automáticamente la lógica del juego si no está asignada
        if (logicaJuego == null)
        {
            logicaJuego = FindObjectOfType<LogicaJuego>();
        }
    }

    void Update()
    {
        // 🔹 Leer datos de MATLAB
        if (stream != null && stream.DataAvailable)
        {
            byte[] bytes = new byte[1024];
            int length = stream.Read(bytes, 0, bytes.Length);
            data = Encoding.UTF8.GetString(bytes, 0, length).Trim();

            Debug.Log("Recibido: " + data);

            currentCommand = data;
        }

        // 🔹 Movimiento continuo
        if (currentCommand == "LEFT")
        {
            transform.Translate(Vector3.left * speed * Time.deltaTime);
        }
        else if (currentCommand == "RIGHT")
        {
            transform.Translate(Vector3.right * speed * Time.deltaTime);
        }
    }

    // 🔹 Acción GRAB
    void LateUpdate()
    {
        if (currentCommand == "GRAB")
        {
            if (palabraActual != null)
            {
                string nombrePalabra = palabraActual.name;

                Debug.Log("COGER PALABRA: " + nombrePalabra);

                // 🔥 LLAMADA A TU LÓGICA REAL DEL JUEGO
                if (logicaJuego != null)
                {
                    logicaJuego.GanarPalabra(nombrePalabra);
                }

                Destroy(palabraActual);
                palabraActual = null;
            }
            else
            {
                Debug.Log("No hay palabra para coger");
            }

            currentCommand = ""; // evitar repetir
        }
    }

    // 🔹 DETECCIÓN DE COLISIÓN (2D)
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Palabra"))
        {
            palabraActual = other.gameObject;
            Debug.Log("Tocando palabra: " + palabraActual.name);
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Palabra"))
        {
            palabraActual = null;
        }
    }

    void OnApplicationQuit()
    {
        if (stream != null) stream.Close();
        if (client != null) client.Close();
        if (server != null) server.Stop();
    }
}