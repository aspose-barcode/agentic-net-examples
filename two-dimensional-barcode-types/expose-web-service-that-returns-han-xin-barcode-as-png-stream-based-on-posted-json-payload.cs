// Title: Generate Han Xin barcode from JSON payload and output as Base64 PNG
// Description: Demonstrates creating a Han Xin barcode using Aspose.BarCode, reading parameters from a JSON request, and returning the PNG image as a Base64 string.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, showcasing how to use BarcodeGenerator, EncodeTypes, and HanXin-specific parameters (EncodeMode, ErrorLevel, Version) to produce a barcode image. Typical use cases include web services that need to generate barcodes on‑the‑fly based on client data. Developers often need to parse input, configure barcode settings, and stream the resulting image in common formats such as PNG.
// Prompt: Expose a web service that returns Han Xin barcode as PNG stream based on posted JSON payload.
// Tags: hanxin, barcode, generation, png, json, aspose.barcode

using System;
using System.IO;
using System.Text.Json;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing.Imaging;

/// <summary>
/// Example program that generates a Han Xin barcode from a JSON payload and outputs the PNG image as a Base64 string.
/// </summary>
class Program
{
    /// <summary>
    /// Model representing the expected JSON request payload.
    /// </summary>
    class HanXinRequest
    {
        public string CodeText { get; set; }
        public string EncodeMode { get; set; }
        public string ErrorLevel { get; set; }
    }

    /// <summary>
    /// Entry point of the example. Parses a simulated JSON request, configures the barcode generator,
    /// creates a Han Xin barcode, and writes the PNG image as a Base64 string to the console.
    /// </summary>
    static void Main()
    {
        // Simulated JSON payload that a client would POST to the web service.
        string jsonPayload = "{\"codeText\":\"1234567890\",\"encodeMode\":\"Auto\",\"errorLevel\":\"L2\"}";

        // Deserialize the JSON payload into a strongly‑typed request object.
        HanXinRequest request = JsonSerializer.Deserialize<HanXinRequest>(jsonPayload);
        if (request == null || string.IsNullOrWhiteSpace(request.CodeText))
        {
            Console.WriteLine("Invalid request payload.");
            return;
        }

        // Resolve the EncodeMode enum from the request string, defaulting to Auto on failure.
        HanXinEncodeMode encodeMode = HanXinEncodeMode.Auto;
        if (!string.IsNullOrWhiteSpace(request.EncodeMode))
        {
            if (!Enum.TryParse<HanXinEncodeMode>(request.EncodeMode, true, out encodeMode))
            {
                Console.WriteLine($"Unknown EncodeMode: {request.EncodeMode}. Using default Auto.");
                encodeMode = HanXinEncodeMode.Auto;
            }
        }

        // Resolve the ErrorLevel enum from the request string, defaulting to L1 on failure.
        HanXinErrorLevel errorLevel = HanXinErrorLevel.L1;
        if (!string.IsNullOrWhiteSpace(request.ErrorLevel))
        {
            if (!Enum.TryParse<HanXinErrorLevel>(request.ErrorLevel, true, out errorLevel))
            {
                Console.WriteLine($"Unknown ErrorLevel: {request.ErrorLevel}. Using default L1.");
                errorLevel = HanXinErrorLevel.L1;
            }
        }

        // Create a BarcodeGenerator for the Han Xin symbology with the supplied code text.
        using (var generator = new BarcodeGenerator(EncodeTypes.HanXin, request.CodeText))
        {
            // Apply the resolved Han Xin specific parameters.
            generator.Parameters.Barcode.HanXin.EncodeMode = encodeMode;
            generator.Parameters.Barcode.HanXin.ErrorLevel = errorLevel;
            generator.Parameters.Barcode.HanXin.Version = HanXinVersion.Auto;

            // Generate the barcode image into a memory stream.
            using (var ms = new MemoryStream())
            {
                try
                {
                    generator.Save(ms, BarCodeImageFormat.Png);
                    ms.Position = 0;

                    // Convert the PNG bytes to a Base64 string for easy transport (e.g., HTTP response body).
                    string base64 = Convert.ToBase64String(ms.ToArray());
                    Console.WriteLine("Generated PNG (Base64):");
                    Console.WriteLine(base64);
                }
                catch (BarCodeException ex)
                {
                    Console.WriteLine($"Barcode generation failed: {ex.Message}");
                }
            }
        }
    }
}