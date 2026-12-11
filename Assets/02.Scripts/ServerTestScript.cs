using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.Networking;
using System.Threading.Tasks;
using UnityEngine.UI;

public enum OperationType
{
    Add,
    Sub,
    Mul,
    Div
}

// 서버의 사칙연산 API에 두 수를 쿼리 매개변수로 보내는 연습 스크립트
public class ServerTestScript : MonoBehaviour
{
    [SerializeField] private string _baseUrl = "http://127.0.0.1:8000";
    [SerializeField] private string _operation = "add";
    [SerializeField] private int _number1 = 1;
    [SerializeField] private int _number2 = 2;

    [SerializeField] private TMP_InputField _inputField1;
    [SerializeField] private TMP_InputField _inputField2;

    private void Start()
    {
    }


    public async void Add()
    {
        //StartCoroutine(GetAddResult());
        string result = await GetCalculate(OperationType.Add);
    }

    public void Sub()
    {
        StartCoroutine(GetSubResult());
    }

    public void Mul()
    {
        StartCoroutine(GetMulResult());
    }

    public void Div()
    {
        StartCoroutine(GetDivResult());
    }

    private async Task<string> GetCalculate(OperationType type)
    {
        if (int.TryParse(_inputField1.text, out _number1) == false) return null;
        if (int.TryParse(_inputField2.text, out _number2) == false) return null;

        // 경로 뒤에 ?이름=값&이름=값으로 두 수를 붙인다
        string url = $"{_baseUrl}/{type.ToString().ToLower()}?number1={_number1}&number2={_number2}";

        // 주소로 GET 요청을 만들고, 응답이 올 때까지 기다린다
        using UnityWebRequest request = UnityWebRequest.Get(url);
        await request.SendWebRequest();

        // 실패했으면 상태 코드와 서버가 보낸 본문을 남기고 끝낸다
        if (request.result != UnityWebRequest.Result.Success)
        {
            Debug.LogError($"계산하지 못했습니다: {request.responseCode}, {request.downloadHandler.text}");
            return null;
        }

        // 받은 JSON 글자를 그대로 찍는다
        Debug.Log($"{url} → {request.downloadHandler.text}");
        return request.downloadHandler.text;
    }

    private IEnumerator GetAddResult()
    {
        if (int.TryParse(_inputField1.text, out _number1) == false) yield break;
        if (int.TryParse(_inputField2.text, out _number2) == false) yield break;

        // 경로 뒤에 ?이름=값&이름=값으로 두 수를 붙인다
        string url = $"{_baseUrl}/{_operation}?number1={_number1}&number2={_number2}";

        // 주소로 GET 요청을 만들고, 응답이 올 때까지 기다린다
        using UnityWebRequest request = UnityWebRequest.Get(url);
        yield return request.SendWebRequest();

        // 실패했으면 상태 코드와 서버가 보낸 본문을 남기고 끝낸다
        if (request.result != UnityWebRequest.Result.Success)
        {
            Debug.LogError($"계산하지 못했습니다: {request.responseCode}, {request.downloadHandler.text}");
            yield break;
        }

        // 받은 JSON 글자를 그대로 찍는다
        Debug.Log($"{url} → {request.downloadHandler.text}");
    }

    private IEnumerator GetSubResult()
    {
        if (int.TryParse(_inputField1.text, out _number1) == false) yield break;
        if (int.TryParse(_inputField2.text, out _number2) == false) yield break;

        // 경로 뒤에 ?이름=값&이름=값으로 두 수를 붙인다
        string url = $"{_baseUrl}/sub?number1={_number1}&number2={_number2}";

        // 주소로 GET 요청을 만들고, 응답이 올 때까지 기다린다
        using UnityWebRequest request = UnityWebRequest.Get(url);
        yield return request.SendWebRequest();

        // 실패했으면 상태 코드와 서버가 보낸 본문을 남기고 끝낸다
        if (request.result != UnityWebRequest.Result.Success)
        {
            Debug.LogError($"계산하지 못했습니다: {request.responseCode}, {request.downloadHandler.text}");
            yield break;
        }

        // 받은 JSON 글자를 그대로 찍는다
        Debug.Log($"{url} → {request.downloadHandler.text}");
    }

    private IEnumerator GetMulResult()
    {
        if (int.TryParse(_inputField1.text, out _number1) == false) yield break;
        if (int.TryParse(_inputField2.text, out _number2) == false) yield break;

        // 경로 뒤에 ?이름=값&이름=값으로 두 수를 붙인다
        string url = $"{_baseUrl}/mul?number1={_number1}&number2={_number2}";

        // 주소로 GET 요청을 만들고, 응답이 올 때까지 기다린다
        using UnityWebRequest request = UnityWebRequest.Get(url);
        yield return request.SendWebRequest();

        // 실패했으면 상태 코드와 서버가 보낸 본문을 남기고 끝낸다
        if (request.result != UnityWebRequest.Result.Success)
        {
            Debug.LogError($"계산하지 못했습니다: {request.responseCode}, {request.downloadHandler.text}");
            yield break;
        }

        // 받은 JSON 글자를 그대로 찍는다
        Debug.Log($"{url} → {request.downloadHandler.text}");
    }

    private IEnumerator GetDivResult()
    {
        if (int.TryParse(_inputField1.text, out _number1) == false) yield break;
        if (int.TryParse(_inputField2.text, out _number2) == false) yield break;

        // 경로 뒤에 ?이름=값&이름=값으로 두 수를 붙인다
        string url = $"{_baseUrl}/div?number1={_number1}&number2={_number2}";

        // 주소로 GET 요청을 만들고, 응답이 올 때까지 기다린다
        using UnityWebRequest request = UnityWebRequest.Get(url);
        yield return request.SendWebRequest();

        // 실패했으면 상태 코드와 서버가 보낸 본문을 남기고 끝낸다
        if (request.result != UnityWebRequest.Result.Success)
        {
            Debug.LogError($"계산하지 못했습니다: {request.responseCode}, {request.downloadHandler.text}");
            yield break;
        }

        // 받은 JSON 글자를 그대로 찍는다
        Debug.Log($"{url} → {request.downloadHandler.text}");
    }
}