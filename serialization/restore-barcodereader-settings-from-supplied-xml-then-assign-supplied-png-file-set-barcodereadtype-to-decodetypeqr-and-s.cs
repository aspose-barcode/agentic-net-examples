// Title: Decode QR barcodes using imported BarCodeReader settings and export results to JSON
// Description: Demonstrates loading BarCodeReader configuration from an XML file, applying it to a PNG image, decoding QR codes, and writing the extracted CodeText values to a JSON file.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition category, illustrating how to import reader settings (BarCodeReader.ImportFromXml), set the image source (SetBarCodeImage), specify a decode type (SetBarCodeReadType), and process results for common output formats like JSON. Developers often need to reuse configured readers across projects or environments and serialize decoded data for downstream processing.
// Prompt: Restore BarCodeReader settings from supplied XML, then assign a supplied PNG file, set BarCodeReadType to DecodeType.QR, and save decoded CodeText values to JSON.
// Tags: qr, barcode reading, json, aspose.barcode, aspose.barcode.recognition

using System;
using System.IO;
using System.Collections.Generic;
using System.Text.Json;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Demonstrates importing BarCodeReader settings from XML, decoding QR codes from an image, and saving results to JSON.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Performs the import, decoding, and JSON serialization steps.
    /// </summary>
    static void Main()
    {
        // Define file paths (replace with actual paths as needed)
        string xmlPath = "readerSettings.xml";
        string imagePath = "barcode.png";
        string jsonPath = "decoded.json";

        // Verify that the XML configuration file exists
        if (!File.Exists(xmlPath))
        {
            Console.WriteLine($"XML file not found: {xmlPath}");
            return;
        }

        // Verify that the image file exists
        if (!File.Exists(imagePath))
        {
            Console.WriteLine($"Image file not found: {imagePath}");
            return;
        }

        // Import reader settings from the XML file
        using (BarCodeReader reader = BarCodeReader.ImportFromXml(xmlPath))
        {
            // Assign the image to the reader and restrict decoding to QR codes
            reader.SetBarCodeImage(imagePath);
            reader.SetBarCodeReadType(DecodeType.QR);

            // Perform barcode detection and decoding
            BarCodeResult[] results = reader.ReadBarCodes();

            // Collect non‑empty CodeText values from the results
            List<string> codeTexts = new List<string>();
            foreach (BarCodeResult result in results)
            {
                if (!string.IsNullOrEmpty(result.CodeText))
                {
                    codeTexts.Add(result.CodeText);
                }
            }

            // Serialize the list of CodeText values to a formatted JSON string
            string json = JsonSerializer.Serialize(
                codeTexts,
                new JsonSerializerOptions { WriteIndented = true });

            // Write the JSON output to the specified file
            File.WriteAllText(jsonPath, json);
            Console.WriteLine($"Decoded {codeTexts.Count} barcode(s). JSON saved to {jsonPath}");
        }
    }
}