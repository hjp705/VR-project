using System;
using UnityEngine;
using UnityEngine.InputSystem;
#if UNITY_EDITOR_WIN || UNITY_STANDALONE_WIN
using System.IO.Ports;
#endif

public class ArduinoSerial : MonoBehaviour
{
    public string portName = "COM8";
    public int baudRate = 115200;
    [Range(0, 1023)] public int centerX = 512;
    [Range(0, 1023)] public int centerY = 512;
    [Range(0, 1)] public float deadZone = 0.1f;
    public bool simulateInput;

    public Vector2 Joystick => Time.unscaledTime - lastReceiveTime <= 0.3f
        ? joystick : Vector2.zero;
    public string LastLedCommand { get; private set; }

    private Vector2 joystick;
    private float lastReceiveTime = float.NegativeInfinity;
#if UNITY_EDITOR_WIN || UNITY_STANDALONE_WIN
    private SerialPort serialPort;
    private static ArduinoSerial portOwner;
    private string buffer = "";
#endif

    void OnEnable()
    {
#if UNITY_EDITOR_WIN || UNITY_STANDALONE_WIN
        if (simulateInput)
            return;
        if (portOwner != null)
        {
            Debug.LogError("An ArduinoSerial instance already owns the connection.", this);
            return;
        }

        try
        {
            serialPort = new SerialPort(portName, baudRate) { NewLine = "\n", WriteTimeout = 50 };
            serialPort.Open();
            portOwner = this;
            Debug.Log($"Arduino serial port opened: {portName}", this);
        }
        catch (Exception error)
        {
            Debug.LogError($"Cannot open {portName}: {error.Message}", this);
            ClosePort();
        }
#endif
    }

    void Update()
    {
        if (simulateInput)
        {
            var keyboard = Keyboard.current;
            if (keyboard != null)
            {
                int x = (keyboard.dKey.isPressed ? 1 : 0) - (keyboard.aKey.isPressed ? 1 : 0);
                int y = (keyboard.wKey.isPressed ? 1 : 0) - (keyboard.sKey.isPressed ? 1 : 0);
                ParseLine($"JOY:{(x == 0 ? centerX : x > 0 ? 1023 : 0)},{(y == 0 ? centerY : y > 0 ? 1023 : 0)}");
            }
            return;
        }
#if UNITY_EDITOR_WIN || UNITY_STANDALONE_WIN
        if (serialPort == null)
            return;

        try
        {
            buffer += serialPort.ReadExisting();
            int start = 0;
            int end;
            while ((end = buffer.IndexOf('\n', start)) >= 0)
            {
                if (end - start <= 64)
                    ParseLine(buffer.Substring(start, end - start).TrimEnd('\r'));
                start = end + 1;
            }
            buffer = buffer.Substring(start);
            if (buffer.Length > 4096)
                buffer = "";
        }
        catch (Exception error)
        {
            Debug.LogError($"Serial read failed on {portName}: {error.Message}", this);
            ClosePort();
        }
#endif
    }

    private void ParseLine(string line)
    {
        if (!line.StartsWith("JOY:", StringComparison.Ordinal))
            return;
        var axes = line.Substring(4).Split(',');
        if (axes.Length != 2 || !int.TryParse(axes[0], out int x) ||
            !int.TryParse(axes[1], out int y) || x < 0 || x > 1023 || y < 0 || y > 1023)
            return;

        joystick = new Vector2(Normalize(x, centerX), Normalize(y, centerY));
        lastReceiveTime = Time.unscaledTime;
    }

    private float Normalize(int raw, int center)
    {
        float range = Mathf.Max(1, raw >= center ? 1023 - center : center);
        float value = Mathf.Clamp((raw - center) / range, -1f, 1f);
        return Mathf.Abs(value) <= deadZone ? 0f : value;
    }

    public void LEDOn() => SendCommand("LED:1");
    public void LEDOff() => SendCommand("LED:0");

    private void SendCommand(string command)
    {
        if (simulateInput)
        {
            LastLedCommand = command;
            Debug.Log($"Simulated serial output: {command}", this);
            return;
        }
#if UNITY_EDITOR_WIN || UNITY_STANDALONE_WIN
        try
        {
            if (serialPort != null && serialPort.IsOpen)
            {
                serialPort.WriteLine(command);
                LastLedCommand = command;
                return;
            }
        }
        catch (Exception error)
        {
            Debug.LogError($"Failed to send {command} on {portName}: {error.Message}", this);
            return;
        }
#endif
        Debug.LogError($"Failed to send {command}: no open USB serial port.", this);
    }

    void OnDisable()
    {
        lastReceiveTime = float.NegativeInfinity;
#if UNITY_EDITOR_WIN || UNITY_STANDALONE_WIN
        ClosePort();
#endif
    }

#if UNITY_EDITOR_WIN || UNITY_STANDALONE_WIN
    private void ClosePort()
    {
        buffer = "";
        lastReceiveTime = float.NegativeInfinity;
        var port = serialPort;
        serialPort = null;
        if (portOwner == this)
            portOwner = null;

        try
        {
            port?.Dispose();
        }
        catch (Exception error)
        {
            Debug.LogError($"Failed to close {portName}: {error.Message}", this);
        }
    }
#endif
}
