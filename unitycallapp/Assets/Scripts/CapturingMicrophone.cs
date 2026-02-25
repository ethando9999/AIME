using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Net.Http;
using System.Threading.Tasks;
using System.Threading;
using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;
using UnityEngine.Networking;
using WebSocketSharp;
using System.Security.Authentication;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json;
using System.Text;
using Cysharp.Threading.Tasks;

public class CapturingMicrophone : MonoBehaviour
{
    private AudioClip micClip;

    private int sampleRate = 48000;
    private int maxRecordingTime = 5; // Maximum recording time in seconds

    private string serverUrl = "ws://127.0.0.1:5000/conversation"; // The URL of the server endpoint
    private string filePath, audioFilePath;

    private bool isGetingData = false;
    private WebSocket ws;
    [SerializeField] private AudioSource audioSource;
    Queue<string> queue_messageData = new Queue<string>();
    private void Start()
    {
        filePath = Path.Combine(Application.streamingAssetsPath, "request.wav"); // Save the recording in the persistent data path
        audioFilePath = Path.Combine(Application.streamingAssetsPath, "respone.wav"); //  The path to the input audio file
        ConnectWebSocket();


    }

    private void OnDisable()
    {
        StopAllCoroutines();
    }



    void Update()
    {
        if (Input.GetKeyDown(KeyCode.R)) // Start recording on key press (here, "R")
        {
            StartRecording();
        }
        if (Input.GetKeyUp(KeyCode.R)) // Stop recording on key release
        {
            StopRecording();
        }
        ProcessMessage();
        //handle play voice
        //if (!audioSource.isPlaying && !isPlayingSound)
        //{
        //    if (audioSource.clip != null)
        //    {
                
        //        //CallApi(audioFilePath);
        //        //Send(audioFilePath);
        //    }
        //}
        //if (/*!audioSource[1].isPlaying &&*/ !audioSource.isPlaying && !isPlayingSound)
        //{
        //    if (audioSource.clip != null)
        //    {
        //        isPlayingSound = true;
        //        Debug.Log("VOICE 0 PLAY");
        //        audioSource.Play();
        //        //CallApi(audioFilePath);
        //        Send(audioFilePath);
        //        StartCoroutine(ResetClip(audioSource, audioSource.clip.length));
        //    }
        //    //else if (audioSource[1].clip != null)
        //    //{
        //    //	isPlayingSound = true;
        //    //	Debug.Log("VOICE 1 PLAY");
        //    //	audioSource[1].Play();
        //    //	CallApi(audioFilePath);
        //    //	StartCoroutine(ResetClip(audioSource[1], audioSource[1].clip.length));
        //    //}
        //    if (audioSource.clip != null /*&& audioSource[1].clip != null && audioSource[1].isPlaying */&& audioSource.isPlaying) Debug.Log("ERROR, RETRY TEST");
        //}
    }

    void StartRecording()
    {
        Debug.Log("Started recording.");
        micClip = Microphone.Start(null, false, maxRecordingTime, sampleRate);
    }

    void StopRecording()
    {
        Debug.Log("Stopped recording.");
        Microphone.End(null);

        // Save the recording to a WAV file
        SaveWavFile(filePath, micClip);
    }

    void SaveWavFile(string filePath, AudioClip clip)
    {
        // Convert the AudioClip to a float array
        float[] samples = new float[clip.samples];
        clip.GetData(samples, 0);

        // Create a WAV file with the float array data
        FileStream fileStream = new FileStream(filePath, FileMode.Create);
        BinaryWriter writer = new BinaryWriter(fileStream);

        writer.Write(new char[4] { 'R', 'I', 'F', 'F' }); // RIFF header
        writer.Write((int)(samples.Length * 2 + 36)); // File size - 36 + size of data chunk
        writer.Write(new char[8] { 'W', 'A', 'V', 'E', 'f', 'm', 't', ' ' }); // Format chunk
        writer.Write((int)16); // Format chunk length
        writer.Write((short)1); // Audio format (1 = PCM)
        writer.Write((short)1); // Number of channels
        writer.Write((int)sampleRate); // Sample rate
        writer.Write((int)(sampleRate * 2)); // Byte rate (sample rate * 2 * channels)
        writer.Write((short)2); // Block align (2 = 16-bit stereo)
        writer.Write((short)16); // Bits per sample
        writer.Write(new char[4] { 'd', 'a', 't', 'a' }); // Data chunk
        writer.Write((int)(samples.Length * 2)); // Data chunk length

        for (int i = 0; i < samples.Length; i++)
        {
            writer.Write((short)(samples[i] * 32767f));
        }

        writer.Close();
        fileStream.Close();
        //CallApi(filePath);
        Send(filePath);
    }
    private void ConnectWebSocket()
    {
        // Replace "ws://localhost:3000" with the WebSocket server address
        ws = new WebSocket(serverUrl);

        // Event called when the WebSocket connection is opened
        ws.OnOpen += (sender, e) =>
        {
            Debug.Log("WebSocket connection open!");
        };

        // Event called when a message is received from the WebSocket server
        ws.OnMessage += (sender, e) =>
       {
           WebSocketMessage message = JsonConvert.DeserializeObject<WebSocketMessage>(e.Data);
           if (message.Data != null)
           {
               queue_messageData.Enqueue(message.Data);

            }
       };
        
        // Event called when the WebSocket connection is closed
        ws.OnClose += (sender, e) =>
        {
            Debug.Log("WebSocket connection closed!");
            ConnectWebSocket();
        };
        ws.SslConfiguration.EnabledSslProtocols = SslProtocols.None;
        // Start the WebSocket connection
        ws.Connect();
        InitSpeech();


    }
    private void ProcessMessage()
    {
        if (queue_messageData.Count > 0 && !isGetingData)
        {
            isGetingData = true;
            string data = queue_messageData.Dequeue();
            byte[] responseBytes = Convert.FromBase64String(data);
            File.WriteAllBytes(audioFilePath, responseBytes);
            StartCoroutine(GetAudioClip());
        }
    }
    private void InitSpeech()
    {
        var json = new
        {
            type = "websocket_audio_config_start",
            input_audio_config = new
            {
                sampling_rate = 48000,
                audio_encoding = "linear16",
                chunk_size = 2048
            },
            output_audio_config = new
            {
                sampling_rate = 44100,
                audio_encoding = "linear16"
            }
        };
        var jsonString = JsonConvert.SerializeObject(json);
        ws.Send(jsonString);
    }
    private void Send(string path)
    {
        byte[] audioData = File.ReadAllBytes(path);
        string base64String = Convert.ToBase64String(audioData);
        var json = new
        {
            type = "websocket_audio",
            data = base64String
        };
        var jsonString = JsonConvert.SerializeObject(json);
        Debug.LogError(jsonString);
        ws.Send(jsonString);
    }

    //async void CallApi(string path)//Call HTTP
    //{
    //    Debug.Log("CALL_API");

    //    byte[] audioData = File.ReadAllBytes(path);
    //    // Create a multipart/form-data content with the audio data
    //    MultipartFormDataContent content = new MultipartFormDataContent();
    //    content.Add(new ByteArrayContent(audioData), "file", "request.wav");

    //    // Create a POST request with the content
    //    using (HttpClient client = new HttpClient())
    //    {
    //        HttpResponseMessage response = await client.PostAsync(serverUrl, content);

    //        if (response.IsSuccessStatusCode)
    //        {
    //            Debug.Log("SUCCESS " + response.IsSuccessStatusCode);
    //            // Save the response as a file
    //            byte[] responseBytes = await response.Content.ReadAsByteArrayAsync();
    //            File.WriteAllBytes(audioFilePath, responseBytes);
    //            StartCoroutine(GetAudioClip());
    //        }
    //        else
    //        {
    //            Debug.LogError($"Failed to upload audio: {response.StatusCode} {response.ReasonPhrase}");
    //        }
    //    }
    //}

    IEnumerator GetAudioClip()
    {
        using (UnityWebRequest www = UnityWebRequestMultimedia.GetAudioClip(audioFilePath, AudioType.WAV))
        {
            yield return www.SendWebRequest();

            if (www.result == UnityWebRequest.Result.ConnectionError)
            {
                Debug.Log(www.error);
            }
            else
            {
                AudioClip myClip = DownloadHandlerAudioClip.GetContent(www);
                Debug.Log("SET VOICE ");
                audioSource.clip = myClip;
                Debug.Log("VOICE PLAY");
                audioSource.Play();
                StartCoroutine(ResetClip(audioSource, audioSource.clip.length)); 

            }
        }
    }

    IEnumerator ResetClip(AudioSource audioSource, float time)
    {
        yield return new WaitForSeconds(time);

        Debug.Log("RESET");

        audioSource.Stop();
        audioSource.clip = null;

        isGetingData = false;
    }
    void OnDestroy()
    {
        // Close the WebSocket connection when the script is destroyed
        if (ws != null)
        {
            ws.Close();
        }
    }

    public class WebSocketMessage
    {
        public string Type { get; set; }
        public string Data { get; set; }
    }
}
