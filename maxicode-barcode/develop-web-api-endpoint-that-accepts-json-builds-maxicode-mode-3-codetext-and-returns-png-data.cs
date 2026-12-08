// Title: Generate MaxiCode Mode 3 Barcode from JSON and Return PNG
// Description: Demonstrates parsing a JSON payload, constructing a MaxiCode Mode 3 codetext, and generating a PNG image using Aspose.BarCode.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, focusing on complex barcode types such as MaxiCode. It showcases the use of ComplexBarcodeGenerator, MaxiCodeCodetextMode3, and related classes to create custom codetext from structured data, a common requirement for shipping and logistics applications. Developers often need to serialize barcode images for web APIs, making this pattern useful for RESTful services.
// Prompt: Develop a Web API endpoint that accepts JSON, builds a MaxiCode Mode 3 codetext, and returns PNG data.
// Tags: maxicode, barcode generation, png, json, aspose.barcode, complexbarcode

using System;
using System.IO;
using System.Text.Json;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.ComplexBarcode;
using Aspose.Drawing.Imaging;

/// <summary>
/// Example program that parses JSON input, builds a MaxiCode Mode 3 codetext,
/// generates a PNG barcode image, and outputs the image as a Base64 string.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Simulates receiving a JSON payload,
    /// creates the barcode, and writes the PNG data as Base64 to the console.
    /// </summary>
    static void Main()
    {
        // Simulated JSON request payload
        string jsonPayload = @"{
            ""PostalCode"": ""B1050"",
            ""CountryCode"": 56,
            ""ServiceCategory"": 999,
            ""Message"": ""Hello MaxiCode""
        }";

        // Variables to hold parsed JSON values
        string postalCode = "";
        int countryCode = 0;
        int serviceCategory = 0;
        string message = "";

        // Parse JSON payload
        using (JsonDocument doc = JsonDocument.Parse(jsonPayload))
        {
            JsonElement root = doc.RootElement;
            if (root.TryGetProperty("PostalCode", out JsonElement pcElem))
                postalCode = pcElem.GetString() ?? "";
            if (root.TryGetProperty("CountryCode", out JsonElement ccElem))
                countryCode = ccElem.GetInt32();
            if (root.TryGetProperty("ServiceCategory", out JsonElement scElem))
                serviceCategory = scElem.GetInt32();
            if (root.TryGetProperty("Message", out JsonElement msgElem))
                message = msgElem.GetString() ?? "";
        }

        // Build MaxiCode Mode 3 codetext using parsed values
        var maxiCodeCodetext = new MaxiCodeCodetextMode3
        {
            PostalCode = postalCode,
            CountryCode = countryCode,
            ServiceCategory = serviceCategory
        };

        // Attach a standard second message
        var secondMessage = new MaxiCodeStandardSecondMessage
        {
            Message = message
        };
        maxiCodeCodetext.SecondMessage = secondMessage;

        // Generate barcode and capture PNG bytes
        byte[] pngData;
        using (var generator = new ComplexBarcodeGenerator(maxiCodeCodetext))
        {
            // Optional: adjust module size for better readability
            generator.Parameters.Barcode.XDimension.Pixels = 10f;

            using (var ms = new MemoryStream())
            {
                generator.Save(ms, BarCodeImageFormat.Png);
                pngData = ms.ToArray();
            }
        }

        // Convert PNG bytes to Base64 string (simulating HTTP response body)
        string base64Png = Convert.ToBase64String(pngData);
        Console.WriteLine(base64Png);
    }
}