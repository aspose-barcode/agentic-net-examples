// Title: Generate Mailmark 2D Barcode from JSON
// Description: Demonstrates deserializing a JSON string into a Mailmark2DCodetext object and creating a Mailmark 2‑D barcode image using Aspose.BarCode.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, focusing on complex barcode types such as Mailmark 2‑D. It showcases the use of ComplexBarcodeGenerator, BarCodeImageFormat, and related parameter settings to produce high‑resolution barcode images. Developers working with postal or logistics solutions often need to convert structured data into Mailmark 2‑D barcodes for automated mail processing.
// Prompt: Deserialize JSON back into a Mailmark2DCodetext instance and generate the corresponding barcode.
// Tags: mailmark, 2d barcode, json deserialization, aspnet, aspose.barcode, complexbarcodegenerator, png

using System;
using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;
using Aspose.BarCode.ComplexBarcode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Demonstrates deserialization of Mailmark2DCodetext from JSON and barcode generation.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that deserializes JSON, creates a Mailmark 2D barcode, and saves it as PNG.
    /// </summary>
    static void Main()
    {
        // JSON payload representing a Mailmark2DCodetext object
        string json = @"{
            ""InformationTypeID"": ""0"",
            ""VersionID"": ""1"",
            ""Class"": ""1"",
            ""RTSFlag"": ""0"",
            ""SupplyChainID"": 384224,
            ""ItemID"": 16563762,
            ""DestinationPostCodeAndDPS"": ""EF61AH8T "",
            ""CustomerContent"": ""CUST01"",
            ""CustomerContentEncodeMode"": ""C40"",
            ""DataMatrixType"": ""Type_9""
        }";

        // Configure JSON serializer to ignore case and handle enum strings
        var options = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true,
            Converters = { new JsonStringEnumConverter(JsonNamingPolicy.CamelCase) }
        };

        Mailmark2DCodetext mailmark2d;
        try
        {
            // Attempt to deserialize the JSON into a Mailmark2DCodetext instance
            mailmark2d = JsonSerializer.Deserialize<Mailmark2DCodetext>(json, options);
            if (mailmark2d == null)
            {
                Console.WriteLine("Deserialization returned null.");
                return;
            }
        }
        catch (Exception ex)
        {
            // Output any deserialization errors and abort
            Console.WriteLine($"Failed to deserialize JSON: {ex.Message}");
            return;
        }

        // Determine a temporary file path for the generated PNG image
        string outputPath = Path.Combine(Path.GetTempPath(), "Mailmark2D.png");

        // Generate the Mailmark 2D barcode using the deserialized object
        using (var generator = new ComplexBarcodeGenerator(mailmark2d))
        {
            // Set the X-dimension (module size) to 4 pixels for better readability
            generator.Parameters.Barcode.XDimension.Pixels = 4f;

            // Save the barcode image as PNG
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved
        Console.WriteLine($"Barcode generated and saved to: {outputPath}");
    }
}