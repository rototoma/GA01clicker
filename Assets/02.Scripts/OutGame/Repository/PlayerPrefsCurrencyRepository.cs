using System.Globalization;
using UnityEngine;

public class PlayerPrefsCurrencyRepository : ICurrencyRepository
{
    private const string KeyPrefix = "Currency_";

    public void Save(CurrencyType type, double balance)
    {
        // PlayerPrefs는 double을 지원하지 않아 문자열로 저장한다. "R"은 왕복 변환 시 값이 보존된다.
        PlayerPrefs.SetString(GetKey(type), balance.ToString("R", CultureInfo.InvariantCulture));
        PlayerPrefs.Save();
    }

    public double Load(CurrencyType type)
    {
        string saved = PlayerPrefs.GetString(GetKey(type), string.Empty);
        if (string.IsNullOrEmpty(saved)) return 0;

        if (double.TryParse(saved, NumberStyles.Float, CultureInfo.InvariantCulture, out double balance))
        {
            return balance;
        }

        Debug.LogError($"PlayerPrefsCurrencyRepository: 저장된 값을 읽을 수 없습니다. (type: {type}, value: {saved})");
        return 0;
    }

    private static string GetKey(CurrencyType type)
    {
        return KeyPrefix + type;
    }
}
