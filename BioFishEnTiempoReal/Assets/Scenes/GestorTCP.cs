using System;
using System.Net;
using System.Net.Sockets;
using UnityEngine;

/// <summary>
/// Gestiona la conexión TCP con MATLAB de forma persistente entre escenas.
/// Colócalo en un GameObject vacío en la primera escena.
/// </summary>
public class GestorTCP : MonoBehaviour
{
    public static GestorTCP instancia;
    public int puertoTCP = 55010;

    public TcpListener server;
    public TcpClient client;
    public NetworkStream stream;

    void Awake()
    {
        // Singleton: si ya existe una instancia, destruimos el duplicado
        if (instancia != null) { Destroy(gameObject); return; }
        instancia = this;

        // Este objeto sobrevive al cambio de escena
        DontDestroyOnLoad(gameObject);

        // Arrancamos el servidor TCP una sola vez para todo el juego
        server = new TcpListener(IPAddress.Parse("127.0.0.1"), puertoTCP);
        server.Server.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.ReuseAddress, true);
        server.Start();
        Debug.Log("GestorTCP: esperando MATLAB en puerto " + puertoTCP + "...");
    }

    private void OnApplicationQuit() // Se ejecuta al cerrar Unity
    {
        CerrarConexiones();
    }

    void CerrarConexiones()
    {
        try
        {
            if (stream != null) stream.Close();
            if (client != null) client.Close();
            if (server != null) server.Stop();
            Debug.Log("Puerto liberado con éxito.");
        }
        catch (Exception e)
        {
            Debug.Log("Error al cerrar: " + e.Message);
        }
    }
}