using System.Collections;
using System.Web;
using System.Xml.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Newtonsoft.Json.Linq;
using System.Xml;
using System.Net.Mail;
using System.Net;
namespace Helpers;
internal static class Tools
{

    private static readonly string apiKey = LoadApiKey();

    private static string LoadApiKey()
    {
        // 1. Try loading from environment variable
        var envKey = Environment.GetEnvironmentVariable("GOOGLE_MAPS_API_KEY");
        if (!string.IsNullOrEmpty(envKey))
            return envKey;

        // 2. Try loading from local config file in multiple possible locations
        var pathsToTry = new[]
        {
            @"..\xml\google_maps_key.txt",
            System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, @"..\xml\google_maps_key.txt"),
            System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, @"..\..\..\xml\google_maps_key.txt"),
            @"xml\google_maps_key.txt"
        };

        foreach (var path in pathsToTry)
        {
            try
            {
                if (System.IO.File.Exists(path))
                {
                    return System.IO.File.ReadAllText(path).Trim();
                }
            }
            catch { }
        }

        return ""; // Fallback
    }

    /// <summary>
    /// The key used for encryption and decryption
    /// </summary>
    internal static async Task< Tuple<double, double> > GetCoordinates(string address)
    {
        // Construct the API request URL
        string requestUrl = $"https://maps.googleapis.com/maps/api/geocode/json?address={Uri.EscapeDataString(address)}&key={apiKey}";

        try
        {
            using (HttpClient client = new HttpClient())
            {
                // Send the request and wait for the response
                HttpResponseMessage response = await client.GetAsync(requestUrl);

                // Ensure the response is successful
                if (!response.IsSuccessStatusCode)
                {
                    throw new Exception($"Google API returned status code {response.StatusCode}");
                }

                // Read the response content
                string responseData = await response.Content.ReadAsStringAsync();
                // Deserialize the JSON response
                using var jsonDoc = JsonDocument.Parse(responseData);
                var root = jsonDoc.RootElement;

                // Check if the status is "OK"
                if (root.GetProperty("status").GetString() != "OK")
                {
                    throw new Exception($"Error in Geocoding API: {root.GetProperty("status").GetString()}");
                }

                // Extract latitude and longitude from the JSON response
                var location = root.GetProperty("results")[0].GetProperty("geometry").GetProperty("location");
                double latitude = location.GetProperty("lat").GetDouble();
                double longitude = location.GetProperty("lng").GetDouble();
                return Tuple.Create(latitude, longitude);
            }
        }
        catch (Exception ex)
        {
            throw new Exception($"Failed to retrieve coordinates: {ex.Message}");
        }
    }
    /// <summary>
    /// Overrides the ToString method of the object and returns a string representation of the object's properties.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="t"></param>
    /// <returns></returns>
    /// <exception cref="BO.BlNullPropertyException"></exception>
    internal static string ToStringProperty<T>(this T t)
    {
        Type type = t is not null ? t.GetType() : throw new BO.BlNullPropertyException("Property is null");
        string result = "";
        var properties = type.GetProperties();
        foreach (var prop in properties)
        {
            var value = prop.GetValue(t);
            if (value is IEnumerable && !(value is string))
            {
                result += $"{prop.Name}:\n ";
                foreach (var item in (IEnumerable)value)
                {
                    result += item.ToStringProperty();
                }
            }
            else
            {
                result += $"{prop.Name}: {prop.GetValue(t)} \n";
            }
        }
        return result;
    }
    /// <summary>
    /// Calculates the distance between two points on the Earth's surface.
    /// </summary>
    /// <param name="lat1"></param>
    /// <param name="lon1"></param>
    /// <param name="lat2"></param>
    /// <param name="lon2"></param>
    /// <param name="distanceType"></param>
    /// <returns></returns>
    internal static double CalculateDistance(double lat1, double lon1, double lat2, double lon2, DO.DistanceType distanceType)
    {
        if ((lat1 == 91 && lon1 == 181) || (lat2 == 91 && lon2 == 181))
            return -1;
        switch (distanceType)
        {
            case DO.DistanceType.Air:
                {
                    return Math.Round(AirDistance(lat1, lon1, lat2, lon2), 2);
                }
            // For Now, all the Distance Type is Air
            case DO.DistanceType.Walking:
                {
                    return WalkingDistance(lat1, lon1, lat2, lon2);
                }
            case DO.DistanceType.Driving:
                {
                    return DrivingDistance(lat1, lon1, lat2, lon2);
                }
            default:
                return 0;

        }
    }
    /// <summary>
    /// Calculates the air distance between two points on the Earth's surface.
    /// </summary>
    /// <param name="lat1"></param>
    /// <param name="lon1"></param>
    /// <param name="lat2"></param>
    /// <param name="lon2"></param>
    /// <returns></returns>
    internal static double AirDistance(double lat1, double lon1, double lat2, double lon2)
    {
        const double R = 6371; // Earth's radius in kilometers
        double dLat = ToRadians(lat2 - lat1);
        double dLon = ToRadians(lon2 - lon1);

        double a = Math.Sin(dLat / 2) * Math.Sin(dLat / 2) +
                   Math.Cos(ToRadians(lat1)) * Math.Cos(ToRadians(lat2)) *
                   Math.Sin(dLon / 2) * Math.Sin(dLon / 2);

        double c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));

        return R * c;
    }
    internal static double WalkingDistance(double lat1, double lon1, double lat2, double lon2)
    {
        // Construct the API request URL
        string requestUrl = $"https://maps.googleapis.com/maps/api/directions/json?origin={lat1},{lon1}&destination={lat2},{lon2}&mode=walking&key={apiKey}";

        try
        {
            using (HttpClient client = new HttpClient())
            {
                // Send the request and wait for the response
                HttpResponseMessage response = client.GetAsync(requestUrl).Result;

                // Ensure the response is successful
                if (!response.IsSuccessStatusCode)
                {
                    throw new Exception($"Google API returned status code {response.StatusCode}");
                }

                // Read the response content
                string responseData = response.Content.ReadAsStringAsync().Result;

                // Deserialize the JSON response
                using var jsonDoc = JsonDocument.Parse(responseData);
                var root = jsonDoc.RootElement;

                // Check if the status is "OK"
                if (root.GetProperty("status").GetString() != "OK")
                {
                    throw new Exception($"Error in Directions API: {root.GetProperty("status").GetString()}");
                }

                // Extract the distance from the JSON response
                var route = root.GetProperty("routes")[0];
                var leg = route.GetProperty("legs")[0];
                var distance = leg.GetProperty("distance");
                double distanceInMeters = distance.GetProperty("value").GetDouble();

                // Convert distance from meters to kilometers
                return distanceInMeters / 1000.0;
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Failed to calculate walking distance: {ex.Message}");
            return -1; // Return -1 to indicate an error
        }
    }
    internal static double DrivingDistance(double lat1, double lon1, double lat2, double lon2)
    {
        // Construct the API request URL
        string requestUrl = $"https://maps.googleapis.com/maps/api/directions/json?origin={lat1},{lon1}&destination={lat2},{lon2}&mode=driving&key={apiKey}";

        try
        {
            using (HttpClient client = new HttpClient())
            {
                // Send the request and wait for the response
                HttpResponseMessage response = client.GetAsync(requestUrl).Result;

                // Ensure the response is successful
                if (!response.IsSuccessStatusCode)
                {
                    throw new Exception($"Google API returned status code {response.StatusCode}");
                }

                // Read the response content
                string responseData = response.Content.ReadAsStringAsync().Result;

                // Deserialize the JSON response
                using var jsonDoc = JsonDocument.Parse(responseData);
                var root = jsonDoc.RootElement;

                // Check if the status is "OK"
                if (root.GetProperty("status").GetString() != "OK")
                {
                    throw new Exception($"Error in Directions API: {root.GetProperty("status").GetString()}");
                }

                // Extract the distance from the JSON response
                var route = root.GetProperty("routes")[0];
                var leg = route.GetProperty("legs")[0];
                var distance = leg.GetProperty("distance");
                double distanceInMeters = distance.GetProperty("value").GetDouble();

                // Convert distance from meters to kilometers
                return distanceInMeters / 1000.0;
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Failed to calculate driving distance: {ex.Message}");
            return -1; // Return -1 to indicate an error
        }
    }
    /// <summary>
    /// Converts an angle from degrees to radians.
    /// </summary>
    /// <param name="angle"></param>
    /// <returns></returns>
    private static double ToRadians(double angle)
    {
        return angle * (Math.PI / 180);
    }

    private static readonly HttpClient client = new HttpClient();

    private const string ApiBaseUrl = "https://maps.googleapis.com/maps/api/directions/xml";

    internal static string GetMapImageWithRoutes(string origin, string destination)
    {
        // הגדרת אמצעי התחבורה
        var modes = new[] { "walking", "driving", "bicycling" };

        // יצירת בסיס URL לתמונה סטטית של המפה
        var staticMapUrl = "https://maps.googleapis.com/maps/api/staticmap?size=800x800";

        // הוספת מקור ויעד למפה
        staticMapUrl += $"&markers=color:red|label:O|{origin}";
        staticMapUrl += $"&markers=color:blue|label:D|{destination}";

        try
        {
            foreach (var mode in modes)
            {
                // שליחה של בקשה ל-Directions API כדי לקבל את המסלול
                var directionsUrl = $"https://maps.googleapis.com/maps/api/directions/xml?origin={origin}&destination={destination}&mode={mode}&key={apiKey}";
                var directionsResponse = client.GetStringAsync(directionsUrl).Result;  // השגת התגובה באופן סינכרוני

                // פענוח התגובה ל-XML
                var xmlResponse = new XmlDocument();
                xmlResponse.LoadXml(directionsResponse);

                // בדיקה אם התגובה תקינה
                var statusNode = xmlResponse.SelectSingleNode("//status");
                if (statusNode == null || statusNode.InnerText != "OK")
                {
                    throw new Exception($"Error fetching directions: {statusNode?.InnerText}");
                }

                // קבלת ה-polyline של המסלול
                var polylineNode = xmlResponse.SelectSingleNode("//overview_polyline/points");
                var polyline = polylineNode?.InnerText;

                if (string.IsNullOrEmpty(polyline))
                {
                    throw new Exception($"Error: No polyline data found for {mode} mode.");
                }

                // הוספת המסלול למפה
                staticMapUrl += $"&path=enc:{polyline}";
            }
        }
        catch (Exception ex)
        {
            // If the Directions API or anything fails, fall back to basic map URL without route polyline
            Console.WriteLine($"Failed to load map routes: {ex.Message}");
            return staticMapUrl + $"&key={apiKey}";
        }

        // הוספת מפתח ה-API
        staticMapUrl += $"&key={apiKey}";

        return staticMapUrl;
    }

    internal static string MapWithOpenCalls(string mainAddress, IEnumerable<string>? otherAddresses)
    {
        if (string.IsNullOrWhiteSpace(mainAddress))
            throw new ArgumentException("Main address cannot be null or empty", nameof(mainAddress));

        // בסיס ה-URL של המפה
        var baseUrl = "https://maps.googleapis.com/maps/api/staticmap";

        // פרמטרים בסיסיים של המפה
        var parameters = new StringBuilder();
        parameters.Append($"size=600x400&maptype=roadmap");

        // הוספת הכתובת הראשית
        parameters.Append($"&markers=color:red%7Clabel:Me%7C{Uri.EscapeDataString(mainAddress)}");

        // הוספת הכתובות הנוספות
        if (otherAddresses != null)
        {
            var limitedAddresses = otherAddresses.Take(10);  // מגבלת הכתובות ל-10
            foreach (var address in limitedAddresses)
            {
                if (!string.IsNullOrWhiteSpace(address))
                {
                    parameters.Append($"&markers=color:blue%7C{Uri.EscapeDataString(address)}");
                }
            }
        }

        // הוספת מפתח ה-API
        parameters.Append($"&key={apiKey}");

        // יצירת ה-URI הסופי
        return $"{baseUrl}?{parameters}";
    }

    /// <summary>
    /// Encrypts the specified text using the AES encryption algorithm.
    /// </summary>
    /// <param name="text"></param>
    /// <returns></returns>
    private const string myKeyForEncryption = "YourEncryptionKey123";

    internal static string Encrypt(string text)
    {
        using (Aes aesAlg = Aes.Create())
        {
            aesAlg.Mode = CipherMode.ECB;
            aesAlg.Padding = PaddingMode.PKCS7;

            var keyBytes = Encoding.UTF8.GetBytes(myKeyForEncryption);
            Array.Resize(ref keyBytes, aesAlg.KeySize / 8);
            aesAlg.Key = keyBytes;

            using (var encryptor = aesAlg.CreateEncryptor())
            {
                var textBytes = Encoding.UTF8.GetBytes(text);
                var encryptedBytes = encryptor.TransformFinalBlock(textBytes, 0, textBytes.Length);
                return Convert.ToBase64String(encryptedBytes);
            }
        }
    }

    /// <summary>
    /// Decrypts the specified cipher text using the AES encryption algorithm.
    /// </summary>
    /// <param name="cipherText"></param>
    /// <returns></returns>
    internal static string Decrypt(string cipherText)
    {
        using (Aes aesAlg = Aes.Create())
        {
            aesAlg.Mode = CipherMode.ECB;
            aesAlg.Padding = PaddingMode.PKCS7;

            var keyBytes = Encoding.UTF8.GetBytes(myKeyForEncryption);
            Array.Resize(ref keyBytes, aesAlg.KeySize / 8);
            aesAlg.Key = keyBytes;

            using (var decryptor = aesAlg.CreateDecryptor())
            {
                var cipherBytes = Convert.FromBase64String(cipherText);
                var textBytes = decryptor.TransformFinalBlock(cipherBytes, 0, cipherBytes.Length);
                return Encoding.UTF8.GetString(textBytes);
            }
        }
    }
}










