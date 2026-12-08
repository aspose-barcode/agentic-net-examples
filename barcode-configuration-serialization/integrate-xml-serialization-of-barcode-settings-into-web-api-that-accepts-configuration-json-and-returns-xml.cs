// Title: XML Serialization of Barcode Settings for Web API
// Description: Demonstrates converting barcode configuration JSON to Aspose.BarCode XML, then generating a barcode image.
// Category-Description: This example belongs to the Aspose.BarCode serialization category, showing how to use BarcodeGenerator, ExportToXml, and ImportFromXml. Typical use cases include persisting barcode settings, transferring configurations via web services, and recreating barcodes from stored XML. Developers often need to serialize settings for APIs, databases, or configuration files.
/// Prompt: Integrate XML serialization of barcode settings into a web API that accepts configuration JSON and returns XML.
/// Tags: barcode, serialization, xml, json, aspose.barcode, qrcode, image, webapi

using System;
using System.IO;
using System.Text;
using System.Text.Json;
using System.Reflection;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Represents barcode configuration received from a client.
/// </summary>
class BarcodeConfig
{
    public string Symbology { get; set; }
    public string CodeText { get; set; }
    public float XDimensionPixels { get; set; }
    public string BarColor { get; set; }
}

/// <summary>
/// Demonstrates barcode configuration serialization and image generation.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that processes a sample JSON configuration, exports to XML, and creates a barcode image.
    /// </summary>
    static void Main(string[] args)
    {
        // Sample JSON configuration (in a real web API this would come from the request body)
        string json = "{\"Symbology\":\"QRCode\",\"CodeText\":\"Hello World\",\"XDimensionPixels\":3,\"BarColor\":\"Blue\"}";

        // Deserialize JSON into a strongly‑typed configuration object
        BarcodeConfig config;
        try
        {
            config = JsonSerializer.Deserialize<BarcodeConfig>(json);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"JSON deserialization failed: {ex.Message}");
            return;
        }

        // Resolve symbology name to BaseEncodeType using reflection
        FieldInfo field = typeof(EncodeTypes).GetField(config.Symbology);
        if (field == null)
        {
            Console.WriteLine($"Unknown symbology: {config.Symbology}");
            return;
        }

        BaseEncodeType encodeType = (BaseEncodeType)field.GetValue(null);

        // Create barcode generator with the resolved type and code text
        using (var generator = new BarcodeGenerator(encodeType, config.CodeText))
        {
            // Apply X‑dimension setting from JSON
            generator.Parameters.Barcode.XDimension.Pixels = config.XDimensionPixels;

            // Set bar color if a matching static property exists on Aspose.Drawing.Color
            PropertyInfo colorProp = typeof(Aspose.Drawing.Color).GetProperty(config.BarColor, BindingFlags.Public | BindingFlags.Static);
            if (colorProp != null)
            {
                generator.Parameters.Barcode.BarColor = (Aspose.Drawing.Color)colorProp.GetValue(null);
            }

            // Export generator state to XML (in‑memory)
            using (var exportStream = new MemoryStream())
            {
                generator.ExportToXml(exportStream);
                exportStream.Position = 0;

                // Read the XML string
                using (var reader = new StreamReader(exportStream, Encoding.UTF8, true, 1024, leaveOpen: true))
                {
                    string xml = reader.ReadToEnd();
                    Console.WriteLine("Exported XML:");
                    Console.WriteLine(xml);

                    // Import the XML back into a new generator instance
                    using (var importStream = new MemoryStream(Encoding.UTF8.GetBytes(xml)))
                    using (var importedGenerator = BarcodeGenerator.ImportFromXml(importStream))
                    {
                        // Save the barcode image to a temporary file
                        string outputPath = Path.Combine(Path.GetTempPath(), "barcode_output.png");
                        importedGenerator.Save(outputPath, BarCodeImageFormat.Png);
                        Console.WriteLine($"Barcode image saved to: {outputPath}");
                    }
                }
            }
        }

        // Note: In a real web API, the XML string would be returned as the HTTP response body.
    }
}