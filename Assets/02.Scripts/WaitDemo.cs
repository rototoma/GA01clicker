using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Networking;

public class WebDemo : MonoBehaviour
{
    // string Url = $"http://127.0.0.1:8000/add?number1=1&number2=2";
    //
    // async void Start()
    // {
    //     StartCoroutine(GetRoutine());
    //
    //     try
    //     {
    //         using var request = UnityWebRequest.Get(Url);
    //         await Awaitable.FromAsyncOperation(request.SendWebRequest(), destroyCancellationToken);
    //         Log("Awaitable", request);
    //     }
    //     catch (OperationCanceledException)
    //     {
    //     }
    // }
    //
    // IEnumerator GetRoutine()
    // {
    //     using var request = UnityWebRequest.Get(Url);
    //     yield return request.SendWebRequest();
    //     Log("Coroutine", request);
    // }
    //
    // void Log(string label, UnityWebRequest request)
    // {
    //     if (request.result == UnityWebRequest.Result.Success)
    //         Debug.Log($"[{label}] {request.downloadHandler.text} 수신");
    //     else
    //         Debug.LogError($"[{label}] {request.error}");
    // }
}