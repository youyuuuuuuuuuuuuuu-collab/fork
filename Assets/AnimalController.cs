using UnityEngine;
using System.IO.Ports; 
using System.Threading;

public class AnimalController : MonoBehaviour
{
    [Header("--- Arduino 設定 ---")]
    public string portName = "COM3"; 
    public int baudRate = 9600;
    private SerialPort stream;
    
    private Thread readThread;
    private bool isRunning = false;
    private string rawData = "0,0"; 

    [Header("--- 角色移動設定 ---")]
    public float laneDistance = 3.0f; 
    public float moveSpeed = 10f;     
    public float jumpForce = 7f;      
    public float forwardSpeed = 5f;   

    private Rigidbody rb;
    private int currentLane = 0;      
    private bool isGrounded = true;
    
    private int arduinoMove = 0;
    private int arduinoJump = 0;
    private int lastArduinoMove = 0;  

    void Start()
    {
        rb = GetComponent<Rigidbody>();

        try
        {
            stream = new SerialPort(portName, baudRate);
            stream.ReadTimeout = 50;
            stream.Open();

            isRunning = true;
            readThread = new Thread(ReadArduino);
            readThread.Start();
            Debug.Log("Arduino 連線成功！");
        }
        catch (System.Exception e)
        {
            Debug.LogWarning("未接 Arduino，目前僅能自動向前奔跑: " + e.Message);
        }
    }

    void Update()
    {
        ParseArduinoData();

        if (arduinoMove != lastArduinoMove)
        {
            if (arduinoMove != 0) 
            {
                currentLane += arduinoMove;
                currentLane = Mathf.Clamp(currentLane, -1, 1); 
            }
            lastArduinoMove = arduinoMove;
        }

        if (arduinoJump == 1 && isGrounded)
        {
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
            isGrounded = false;
        }

        float targetX = currentLane * laneDistance;
        transform.Translate(Vector3.forward * forwardSpeed * Time.deltaTime);

        Vector3 localPos = transform.position;
        localPos.x = Mathf.Lerp(localPos.x, targetX, Time.deltaTime * moveSpeed);
        transform.position = localPos;
    }

    void ReadArduino()
    {
        while (isRunning && stream != null && stream.IsOpen)
        {
            try
            {
                if (stream.BytesToRead > 0)
                {
                    rawData = stream.ReadLine(); 
                }
            }
            catch (System.TimeoutException) { }
            catch (System.Exception) { }
            Thread.Sleep(10); 
        }
    }

    void ParseArduinoData()
    {
        if (string.IsNullOrEmpty(rawData)) return;

        string[] splitData = rawData.Split(',');
        if (splitData.Length == 2)
        {
            int.TryParse(splitData[0], out arduinoMove);
            int.TryParse(splitData[1], out arduinoJump);
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = true;
        }
    }

    void OnApplicationQuit()
    {
        isRunning = false;
        if (readThread != null && readThread.IsAlive) readThread.Abort();
        if (stream != null && stream.IsOpen) stream.Close();
    }
}
