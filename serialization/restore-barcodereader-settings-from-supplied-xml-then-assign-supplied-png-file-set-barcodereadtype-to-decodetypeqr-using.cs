// Title: Decode QR code from PNG using imported BarCodeReader settings and export to JSON
// Description: This example loads BarCodeReader configuration from an XML file, reads a QR code from a PNG image, and writes the decoded text values to a JSON file.
// Category-Description: Demonstrates Aspose.BarCode barcode recognition workflows that involve importing reader settings, configuring read types, and optimizing performance. It showcases key API classes such as BarCodeReader, BarCodeResult, DecodeType, and QualitySettings, which developers commonly use to customize barcode scanning, handle various symbologies, and export results in formats like JSON. Ideal for scenarios where pre‑defined settings need to be applied to batch‑process images.
// Prompt: Restore BarCodeReader settings from supplied XML, then assign a supplied PNG file, set BarCodeReadType to DecodeType.QR using QualitySettings.HighPerformance, and save decoded CodeText values to JSON.
// Tags: barcode, qr, decode, xml, json, aspose.barcode, reader, qualitysettings, highperformance

using System;
using System.IO;
using System.Collections.Generic;
using System.Text.Json;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Example program that imports BarCodeReader settings from XML, reads QR codes from an image,
/// and saves the decoded text values to a JSON file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define file paths for the XML settings, input image, and output JSON.
        string xmlPath = "readerSettings.xml";
        string imagePath = "barcode.png";
        string jsonPath = "decoded.json";

        // Verify that the XML settings file exists.
        if (!File.Exists(xmlPath))
        {
            Console.WriteLine($"XML file not found: {xmlPath}");
            return;
        }

        // Verify that the image file exists.
        if (!File.Exists(imagePath))
        {
            Console.WriteLine($"Image file not found: {imagePath}");
            return;
        }

        // Collection to hold decoded text values.
        List<string> decodedTexts = new List<string>();

        // Import BarCodeReader settings from the XML file.
        using (BarCodeReader reader = BarCodeReader.ImportFromXml(xmlPath))
        {
            // Assign the PNG image to the reader.
            reader.SetBarCodeImage(imagePath);

            // Configure the reader to decode only QR codes.
            reader.SetBarCodeReadType(DecodeType.QR);

            // Optimize performance for high‑throughput scenarios.
            reader.QualitySettings = QualitySettings.HighPerformance;

            // Perform the barcode reading operation.
            BarCodeResult[] results = reader.ReadBarCodes();

            // Extract non‑empty CodeText values from the results.
            foreach (BarCodeResult result in results)
            {
                if (!string.IsNullOrEmpty(result.CodeText))
                {
                    decodedTexts.Add(result.CodeText);
                }
            }
        }

        // Serialize the list of decoded texts to a formatted JSON string.
        string json = JsonSerializer.Serialize(decodedTexts, new JsonSerializerOptions { WriteIndented = true });

        // Write the JSON output to the specified file.
        File.WriteAllText(jsonPath, json);
        Console.WriteLine($"Decoded code texts saved to {jsonPath}");
    }
}