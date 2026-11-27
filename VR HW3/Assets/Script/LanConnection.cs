
using UnityEngine;
using Unity.Netcode;
using Unity.Netcode.Transports.UTP;

public class LanConnection : MonoBehaviour
{
    public string hostIP = "192.168.137.1";
    public ushort port = 7777;

    public ArduinoSerial arduino;

    void Start()
    {
        Application.runInBackground = true;

        NetworkManager manager =
            NetworkManager.Singleton;

        UnityTransport transport =
            manager.GetComponent<UnityTransport>();

        manager.OnClientConnectedCallback += (id) =>
        {
            Debug.Log("Connected Client ID: " + id);
        };

        manager.OnClientDisconnectCallback += (id) =>
        {
            Debug.Log("Disconnected Client ID: " + id);
        };

#if UNITY_ANDROID && !UNITY_EDITOR

        // Quest Client
        if (arduino != null)
            arduino.enabled = false;

        transport.SetConnectionData(hostIP, port);

        bool started = manager.StartClient();

        Debug.Log("Client starting: " + started);

#else

        // Windows PC Host
        transport.SetConnectionData(
            "127.0.0.1", port, "0.0.0.0");

        bool started = manager.StartHost();

        Debug.Log("Host starting: " + started);

#endif
    }
}


