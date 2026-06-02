// // Filename: C:\UnityProjects\AI Sandbox\Assets\VRMAgentWebSocket.cs
// // VRM Agent WebSocket Controller - Simple WebSocket API for AI Agent Integration
// // Compatible with UniVRM 1.0 and Unity 6.2
// // Uses Unity's built-in WebSocket support (no external packages required)

// using System;
// using System.Collections.Generic;
// using System.Net;
// using System.Net.Sockets;
// using System.Text;
// using System.Threading;
// using UnityEngine;
// using UniVRM10;

// /// <summary>
// /// WebSocket server for controlling VRM avatar via AI agent
// /// Much simpler than HTTP - runs on main thread, no threading issues!
// /// 
// /// Commands:
// ///   {"type": "health"}
// ///   {"type": "context"}
// ///   {"type": "emotion", "value": "happy", "intensity": 0.8}
// /// </summary>
// public class VRMAgentWebSocket : MonoBehaviour
// {
//     [Header("Server Configuration")]
//     [Tooltip("Port for WebSocket server")]
//     public int serverPort = 19192;
    
//     [Tooltip("Enable detailed logging")]
//     public bool verboseLogging = true;

//     [Header("VRM Configuration")]
//     [Tooltip("Leave empty to auto-detect VRM")]
//     public GameObject vrmAvatarRoot;

//     [Header("Animation Configuration")]
//     public float emotionTransitionDuration = 0.3f;
//     public Animator avatarAnimator;

//     // VRM Components
//     private Vrm10Instance vrmInstance;
//     private Vrm10RuntimeExpression vrmExpression;
    
//     // WebSocket Server
//     private TcpListener tcpListener;
//     private List<SimpleWebSocketClient> clients = new List<SimpleWebSocketClient>();
//     private Thread listenerThread;
//     private bool isRunning = false;

//     // Current State
//     private string currentEmotion = "neutral";
//     private string currentAnimation = "idle";
//     private Dictionary<string, float> currentBlendShapes = new Dictionary<string, float>();

//     // Transition tracking
//     private Dictionary<string, float> targetBlendShapes = new Dictionary<string, float>();
//     private Dictionary<string, float> transitionStartValues = new Dictionary<string, float>();
//     private float transitionStartTime = 0f;
//     private bool isTransitioning = false;

//     // Standard VRM expressions
//     private readonly string[] standardExpressions = new string[]
//     {
//         "happy", "angry", "sad", "relaxed", "surprised", "neutral",
//         "aa", "ih", "ou", "ee", "oh",
//         "blink", "blinkLeft", "blinkRight",
//         "lookUp", "lookDown", "lookLeft", "lookRight"
//     };

//     void Start()
//     {
//         Application.runInBackground = true;
//         Time.timeScale = 1f;

//         // Auto-detect VRM
//         if (vrmAvatarRoot == null)
//             vrmAvatarRoot = this.gameObject;

//         vrmInstance = vrmAvatarRoot.GetComponent<Vrm10Instance>();
//         if (vrmInstance != null)
//         {
//             vrmExpression = vrmInstance.Runtime.Expression;
//             Debug.Log("[VRM WebSocket] VRM 1.0 instance found");
//         }
//         else
//         {
//             Debug.LogError("[VRM WebSocket] No Vrm10Instance found!");
//             return;
//         }

//         if (avatarAnimator == null)
//             avatarAnimator = vrmAvatarRoot.GetComponent<Animator>();

//         InitializeBlendShapes();
//         StartServer();
//     }

//     void Update()
//     {
//         // Process client messages (on main thread - no threading issues!)
//         ProcessClientMessages();

//         // Handle transitions
//         if (isTransitioning)
//             UpdateBlendShapeTransition();
//     }

//     void OnDestroy()
//     {
//         StopServer();
//     }

//     void OnApplicationQuit()
//     {
//         StopServer();
//     }

//     #region WebSocket Server

//     private void StartServer()
//     {
//         try
//         {
//             tcpListener = new TcpListener(IPAddress.Parse("127.0.0.1"), serverPort);
//             tcpListener.Start();
//             isRunning = true;

//             listenerThread = new Thread(ListenForClients);
//             listenerThread.IsBackground = true;
//             listenerThread.Start();

//             Debug.Log($"[VRM WebSocket] ✓ Server started on ws://127.0.0.1:{serverPort}");
//             Debug.Log($"[VRM WebSocket] Test in browser console:");
//             Debug.Log($"[VRM WebSocket]   ws = new WebSocket('ws://127.0.0.1:{serverPort}')");
//             Debug.Log($"[VRM WebSocket]   ws.onmessage = e => console.log(JSON.parse(e.data))");
//             Debug.Log($"[VRM WebSocket]   ws.send(JSON.stringify({{type:'health'}}))");
//         }
//         catch (Exception e)
//         {
//             Debug.LogError($"[VRM WebSocket] Failed to start: {e.Message}");
//         }
//     }

//     private void StopServer()
//     {
//         isRunning = false;

//         foreach (var client in clients)
//             client?.Close();
//         clients.Clear();

//         tcpListener?.Stop();
//         listenerThread?.Abort();

//         Debug.Log("[VRM WebSocket] Server stopped");
//     }

//     private void ListenForClients()
//     {
//         while (isRunning)
//         {
//             try
//             {
//                 if (tcpListener.Pending())
//                 {
//                     TcpClient tcpClient = tcpListener.AcceptTcpClient();
//                     var wsClient = new SimpleWebSocketClient(tcpClient);
                    
//                     lock (clients)
//                     {
//                         clients.Add(wsClient);
//                         Debug.Log($"[VRM WebSocket] Client connected (total: {clients.Count})");
//                     }
//                 }
//                 Thread.Sleep(10);
//             }
//             catch (Exception e)
//             {
//                 if (isRunning)
//                     Debug.LogError($"[VRM WebSocket] Listener error: {e.Message}");
//             }
//         }
//     }

//     private void ProcessClientMessages()
//     {
//         lock (clients)
//         {
//             // Remove disconnected clients
//             clients.RemoveAll(c => !c.IsConnected);

//             // Process messages from each client
//             foreach (var client in clients)
//             {
//                 string message;
//                 while ((message = client.ReceiveMessage()) != null)
//                 {
//                     if (verboseLogging)
//                         Debug.Log($"[VRM WebSocket] Received: {message}");

//                     string response = HandleCommand(message);
//                     client.SendMessage(response);
//                 }
//             }
//         }
//     }

//     private string HandleCommand(string json)
//     {
//         try
//         {
//             var cmd = ParseCommand(json);

//             if (cmd.type == "health")
//             {
//                 return GetHealthResponse();
//             }
//             else if (cmd.type == "context")
//             {
//                 return GetContextResponse();
//             }
//             else if (cmd.type == "emotion")
//             {
//                 bool success = SetEmotion(cmd.value, cmd.intensity);
//                 return JsonResponse(success, success ? $"Emotion '{cmd.value}' applied" : $"Unknown emotion: {cmd.value}");
//             }
//             else if (cmd.type == "blendshape")
//             {
//                 bool success = SetBlendShape(cmd.value, cmd.intensity);
//                 return JsonResponse(success, success ? $"Blend shape set" : $"Unknown blend shape");
//             }
//             else
//             {
//                 return JsonResponse(false, $"Unknown command type: {cmd.type}");
//             }
//         }
//         catch (Exception e)
//         {
//             return JsonResponse(false, $"Error: {e.Message}");
//         }
//     }

//     private string GetHealthResponse()
//     {
//         bool vrmReady = vrmInstance != null && vrmExpression != null;
//         string avatarName = vrmInstance != null ? vrmInstance.name : "none";

//         return $@"{{
//     ""status"": ""success"",
//     ""vrmConnected"": {vrmReady.ToString().ToLower()},
//     ""serverVersion"": ""2.0.0-websocket"",
//     ""port"": {serverPort},
//     ""avatarName"": ""{avatarName}"",
//     ""timestamp"": {DateTimeOffset.UtcNow.ToUnixTimeSeconds()}
// }}";
//     }

//     private string GetContextResponse()
//     {
//         Vector3 pos = vrmAvatarRoot.transform.position;
//         Vector3 rot = vrmAvatarRoot.transform.eulerAngles;
//         UpdateCurrentBlendShapes();

//         StringBuilder blendShapesJson = new StringBuilder();
//         blendShapesJson.Append("\"blendShapes\": {");
//         bool first = true;
//         foreach (var kvp in currentBlendShapes)
//         {
//             if (!first) blendShapesJson.Append(",");
//             blendShapesJson.Append($"\"{kvp.Key}\": {kvp.Value:F3}");
//             first = false;
//         }
//         blendShapesJson.Append("}");

//         return $@"{{
//     ""status"": ""success"",
//     ""avatar"": {{
//         ""model"": ""{vrmInstance.name}"",
//         ""position"": {{""x"": {pos.x:F2}, ""y"": {pos.y:F2}, ""z"": {pos.z:F2}}},
//         ""rotation"": {{""x"": {rot.x:F2}, ""y"": {rot.y:F2}, ""z"": {rot.z:F2}}},
//         ""currentEmotion"": ""{currentEmotion}"",
//         ""currentAnimation"": ""{currentAnimation}"",
//         {blendShapesJson},
//         ""isTransitioning"": {isTransitioning.ToString().ToLower()}
//     }},
//     ""timestamp"": {DateTimeOffset.UtcNow.ToUnixTimeSeconds()}
// }}";
//     }

//     private string JsonResponse(bool success, string message)
//     {
//         return $@"{{
//     ""status"": ""{(success ? "success" : "error")}"",
//     ""message"": ""{message}"",
//     ""timestamp"": {DateTimeOffset.UtcNow.ToUnixTimeSeconds()}
// }}";
//     }

//     private Command ParseCommand(string json)
//     {
//         Command cmd = new Command();

//         int typeStart = json.IndexOf("\"type\"") + 7;
//         typeStart = json.IndexOf("\"", typeStart) + 1;
//         int typeEnd = json.IndexOf("\"", typeStart);
//         cmd.type = json.Substring(typeStart, typeEnd - typeStart);

//         if (json.Contains("\"value\""))
//         {
//             int valueStart = json.IndexOf("\"value\"") + 8;
//             valueStart = json.IndexOf("\"", valueStart) + 1;
//             int valueEnd = json.IndexOf("\"", valueStart);
//             cmd.value = json.Substring(valueStart, valueEnd - valueStart);
//         }

//         if (json.Contains("\"intensity\""))
//         {
//             int intensityStart = json.IndexOf("\"intensity\"") + 12;
//             intensityStart = json.IndexOf(":", intensityStart) + 1;
//             int intensityEnd = json.IndexOfAny(new char[] { ',', '}' }, intensityStart);
//             string intensityStr = json.Substring(intensityStart, intensityEnd - intensityStart).Trim();
//             float.TryParse(intensityStr, out cmd.intensity);
//         }

//         return cmd;
//     }

//     private class Command
//     {
//         public string type = "";
//         public string value = "";
//         public float intensity = 0.8f;
//     }

//     #endregion

//     #region VRM Control

//     private void InitializeBlendShapes()
//     {
//         if (vrmExpression == null) return;

//         foreach (string expr in standardExpressions)
//         {
//             currentBlendShapes[expr] = 0f;
//             targetBlendShapes[expr] = 0f;
//             transitionStartValues[expr] = 0f;
//         }
//         currentEmotion = "neutral";
//     }

//     private void UpdateCurrentBlendShapes()
//     {
//         if (vrmExpression == null) return;

//         foreach (string expr in standardExpressions)
//         {
//             try
//             {
//                 currentBlendShapes[expr] = vrmExpression.GetWeight(GetExpressionKey(expr));
//             }
//             catch { }
//         }
//     }

// private bool SetEmotion(string emotion, float intensity = 0.8f)
// {
//     if (vrmExpression == null) return false;

//     emotion = emotion.ToLower();
//     intensity = Mathf.Clamp01(intensity);

//     // Reset all known emotion blendshapes first
//     string[] emotionClips = { "Joy", "Happy", "Angry", "Sad", "Sorrow", "Relaxed", "Surprised", "Fun" };
//     foreach (var clip in emotionClips)
//     {
//         var key = ExpressionKey.CreateCustom(clip);
//         if (vrmExpression.GetWeight(key) > 0f)
//             vrmExpression.SetWeight(key, 0f);
//     }

//     // Now apply the one we want using common names Warudo and most creators use
//     string targetClip = emotion switch
//     {
//         "happy" or "joy"     => "Joy",      // Warudo default
//         "angry" or "mad"     => "Angry",
//         "sad" or "sorrow"    => "Sad",      // or sometimes "Sorrow"
//         "relaxed" or "calm"  => "Relaxed",
//         "surprised" or "shock" => "Surprised",
//         "neutral" or "normal" => null,
//         _                    => null
//     };

//     if (targetClip == null)
//         return false;

//     var expressionKey = ExpressionKey.CreateCustom(targetClip);
//     vrmExpression.SetWeight(expressionKey, intensity);

//     currentEmotion = emotion;
//     if (verboseLogging)
//         Debug.Log($"[VRM WebSocket] Direct applied {targetClip} = {intensity}");

//     return true;
// }

//     // private void StartEmotionTransition(ExpressionKey targetKey, string emotionName, float intensity)
//     // {
//     //     UpdateCurrentBlendShapes();
//     //     foreach (var kvp in currentBlendShapes)
//     //         transitionStartValues[kvp.Key] = kvp.Value;

//     //     foreach (string expr in standardExpressions)
//     //         targetBlendShapes[expr] = 0f;

//     //     targetBlendShapes[emotionName.ToLower()] = Mathf.Clamp01(intensity);

//     //     transitionStartTime = Time.time;
//     //     isTransitioning = true;
//     //     currentEmotion = emotionName;

//     //     if (verboseLogging)
//     //         Debug.Log($"[VRM WebSocket] Transition to {emotionName} ({intensity})");
//     // }

//     // private void UpdateBlendShapeTransition()
//     // {
//     //     float t = Mathf.Clamp01((Time.time - transitionStartTime) / emotionTransitionDuration);
//     //     t = Mathf.SmoothStep(0f, 1f, t);

//     //     foreach (var kvp in targetBlendShapes)
//     //     {
//     //         float start = transitionStartValues.ContainsKey(kvp.Key) ? transitionStartValues[kvp.Key] : 0f;
//     //         float current = Mathf.Lerp(start, kvp.Value, t);

//     //         try
//     //         {
//     //             vrmExpression.SetWeight(GetExpressionKey(kvp.Key), current);
//     //             currentBlendShapes[kvp.Key] = current;
//     //         }
//     //         catch { }
//     //     }

//     //     if (t >= 1f)
//     //         isTransitioning = false;
//     // }

//     private bool SetBlendShape(string name, float value)
//     {
//         if (vrmExpression == null) return false;
//         try
//         {
//             vrmExpression.SetWeight(GetExpressionKey(name), Mathf.Clamp01(value));
//             currentBlendShapes[name.ToLower()] = Mathf.Clamp01(value);
//             return true;
//         }
//         catch { return false; }
//     }

//     // private ExpressionKey GetExpressionKey(string name)
//     // {
//     //     switch (name.ToLower())
//     //     {
//     //         case "happy": return ExpressionKey.Happy;
//     //         case "angry": return ExpressionKey.Angry;
//     //         case "sad": return ExpressionKey.Sad;
//     //         case "relaxed": return ExpressionKey.Relaxed;
//     //         case "surprised": return ExpressionKey.Surprised;
//     //         case "aa": return ExpressionKey.Aa;
//     //         case "ih": return ExpressionKey.Ih;
//     //         case "ou": return ExpressionKey.Ou;
//     //         case "ee": return ExpressionKey.Ee;
//     //         case "oh": return ExpressionKey.Oh;
//     //         case "blink": return ExpressionKey.Blink;
//     //         case "blinkleft": return ExpressionKey.BlinkLeft;
//     //         case "blinkright": return ExpressionKey.BlinkRight;
//     //         case "lookup": return ExpressionKey.LookUp;
//     //         case "lookdown": return ExpressionKey.LookDown;
//     //         case "lookleft": return ExpressionKey.LookLeft;
//     //         case "lookright": return ExpressionKey.LookRight;
//     //         default: return ExpressionKey.Neutral;
//     //     }
//     // }

//     #endregion
// }

// /// <summary>
// /// Simple WebSocket client (handles handshake and framing)
// /// </summary>
// public class SimpleWebSocketClient
// {
//     private TcpClient tcpClient;
//     private NetworkStream stream;
//     private Queue<string> messageQueue = new Queue<string>();
//     private Thread readThread;
//     private bool isConnected = false;
//     private bool handshakeComplete = false;

//     public bool IsConnected => isConnected && tcpClient.Connected;

//     public SimpleWebSocketClient(TcpClient client)
//     {
//         tcpClient = client;
//         stream = client.GetStream();
//         isConnected = true;

//         readThread = new Thread(ReadMessages);
//         readThread.IsBackground = true;
//         readThread.Start();
//     }

//     private void ReadMessages()
//     {
//         try
//         {
//             byte[] buffer = new byte[4096];
//             int bytesRead = stream.Read(buffer, 0, buffer.Length);
//             string request = Encoding.UTF8.GetString(buffer, 0, bytesRead);

//             if (request.Contains("Upgrade: websocket"))
//             {
//                 SendHandshakeResponse(request);
//                 handshakeComplete = true;
//             }

//             while (isConnected && tcpClient.Connected)
//             {
//                 if (stream.DataAvailable)
//                 {
//                     string message = ReadWebSocketFrame();
//                     if (message != null)
//                     {
//                         lock (messageQueue)
//                             messageQueue.Enqueue(message);
//                     }
//                 }
//                 Thread.Sleep(10);
//             }
//         }
//         catch { isConnected = false; }
//     }

//     private void SendHandshakeResponse(string request)
//     {
//         string key = "";
//         foreach (string line in request.Split('\n'))
//         {
//             if (line.StartsWith("Sec-WebSocket-Key:"))
//             {
//                 key = line.Substring(19).Trim();
//                 break;
//             }
//         }

//         string acceptKey = Convert.ToBase64String(
//             System.Security.Cryptography.SHA1.Create().ComputeHash(
//                 Encoding.UTF8.GetBytes(key + "258EAFA5-E914-47DA-95CA-C5AB0DC85B11")
//             )
//         );

//         string response = "HTTP/1.1 101 Switching Protocols\r\n" +
//                          "Upgrade: websocket\r\n" +
//                          "Connection: Upgrade\r\n" +
//                          $"Sec-WebSocket-Accept: {acceptKey}\r\n\r\n";

//         byte[] responseBytes = Encoding.UTF8.GetBytes(response);
//         stream.Write(responseBytes, 0, responseBytes.Length);
//     }

//     private string ReadWebSocketFrame()
//     {
//         try
//         {
//             byte[] header = new byte[2];
//             stream.Read(header, 0, 2);

//             int opcode = header[0] & 0b00001111;
//             bool masked = (header[1] & 0b10000000) != 0;
//             int payloadLen = header[1] & 0b01111111;

//             if (opcode == 8) { isConnected = false; return null; }

//             if (payloadLen == 126)
//             {
//                 byte[] extLen = new byte[2];
//                 stream.Read(extLen, 0, 2);
//                 payloadLen = (extLen[0] << 8) | extLen[1];
//             }

//             byte[] maskKey = new byte[4];
//             if (masked) stream.Read(maskKey, 0, 4);

//             byte[] payload = new byte[payloadLen];
//             stream.Read(payload, 0, payloadLen);

//             if (masked)
//                 for (int i = 0; i < payloadLen; i++)
//                     payload[i] = (byte)(payload[i] ^ maskKey[i % 4]);

//             return Encoding.UTF8.GetString(payload);
//         }
//         catch { return null; }
//     }

//     public string ReceiveMessage()
//     {
//         lock (messageQueue)
//             return messageQueue.Count > 0 ? messageQueue.Dequeue() : null;
//     }

//     public void SendMessage(string message)
//     {
//         if (!handshakeComplete || !isConnected) return;

//         try
//         {
//             byte[] payload = Encoding.UTF8.GetBytes(message);
//             byte[] frame = new byte[payload.Length + 2];

//             frame[0] = 0b10000001;
//             frame[1] = (byte)payload.Length;

//             Array.Copy(payload, 0, frame, 2, payload.Length);
//             stream.Write(frame, 0, frame.Length);
//         }
//         catch { isConnected = false; }
//     }
 
//     public void Close()
//     {
//         isConnected = false;
//         tcpClient?.Close();
//         readThread?.Abort();
//     }
// }