// Title: Generate barcode image from JSON request in a console demo
// Description: Demonstrates how to deserialize a JSON payload, resolve a barcode symbology, and generate a PNG barcode image using Aspose.BarCode.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating the use of BarcodeGenerator, EncodeTypes, and image output formats. Developers creating web APIs or services that need to produce barcodes on‑the‑fly can follow this pattern to parse request data, select the appropriate symbology, and return the generated image (commonly as Base64 or binary). Typical use cases include order processing, ticketing, and inventory systems where barcode images are generated dynamically.
// Prompt: Integrate barcode generation into a web API endpoint that receives JSON payload and returns the barcode image.
// Tags: barcode generation, json, code128, png, base64, aspose.barcode, aspnet core

using System;
using System.IO;
using System.Text.Json;
using System.Reflection;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Demonstrates barcode generation from a JSON payload using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Simple DTO representing the expected JSON request body.
    /// </summary>
    class BarcodeRequest
    {
        public string Symbology { get; set; }
        public string CodeText { get; set; }
    }

    /// <summary>
    /// Entry point that parses a sample JSON request, creates a barcode, and outputs a Base64 PNG image.
    /// </summary>
    static void Main()
    {
        // Sample JSON payload representing a web API request
        string jsonPayload = "{\"Symbology\":\"Code128\",\"CodeText\":\"HelloWorld\"}";

        // Deserialize the JSON payload into a strongly‑typed object
        BarcodeRequest request = JsonSerializer.Deserialize<BarcodeRequest>(jsonPayload);
        if (request == null || string.IsNullOrWhiteSpace(request.Symbology) || string.IsNullOrWhiteSpace(request.CodeText))
        {
            Console.WriteLine("Invalid request payload.");
            return;
        }

        // Resolve the symbology name to the corresponding EncodeTypes enum value using reflection
        FieldInfo field = typeof(EncodeTypes).GetField(request.Symbology);
        if (field == null)
        {
            Console.WriteLine($"Unknown symbology: {request.Symbology}");
            return;
        }

        BaseEncodeType encodeType = (BaseEncodeType)field.GetValue(null);
        if (encodeType == null)
        {
            Console.WriteLine($"Failed to obtain encode type for symbology: {request.Symbology}");
            return;
        }

        // Generate the barcode image with the resolved symbology and provided code text
        using (var generator = new BarcodeGenerator(encodeType, request.CodeText))
        {
            // Optional: set image resolution (dots per inch)
            generator.Parameters.Resolution = 300f;

            using (var memoryStream = new MemoryStream())
            {
                // Save the barcode as PNG into the memory stream
                generator.Save(memoryStream, BarCodeImageFormat.Png);
                byte[] imageBytes = memoryStream.ToArray();

                // Convert the PNG bytes to a Base64 string (simulating an API response)
                string base64Image = Convert.ToBase64String(imageBytes);
                Console.WriteLine(base64Image);
            }
        }

        // Note: In a real web API, the Base64 string would be sent as the HTTP response body
        // with the appropriate content‑type (e.g., image/png). This console example demonstrates
        // the core barcode generation logic required.
    }
}