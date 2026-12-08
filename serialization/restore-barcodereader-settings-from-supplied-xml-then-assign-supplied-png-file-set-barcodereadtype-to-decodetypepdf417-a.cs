// Title: Decode PDF417 Barcodes from Image Using Imported Reader Settings and Export to JSON
// Description: Demonstrates how to import BarCodeReader configuration from an XML file, apply it to a PNG image, decode PDF417 barcodes, and save the extracted CodeText values to a JSON file.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition category, illustrating how to configure a BarCodeReader via XML, perform decoding for specific symbologies, and export results. It showcases key classes such as BarCodeReader, BarCodeResult, and DecodeType, which developers commonly use when processing scanned images, batch decoding, or integrating barcode data into downstream systems. The pattern is useful for automating barcode extraction and persisting results in formats like JSON.
// Prompt: Restore BarCodeReader settings from supplied XML, then assign a supplied PNG file, set BarCodeReadType to DecodeType.Pdf417, and save decoded CodeText values to JSON.
// Tags: barcode, pdf417, decoding, json, aspose.barcode, xml configuration, barcodereader

using System;
using System.IO;
using System.Collections.Generic;
using System.Text.Json;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Example program that imports BarCodeReader settings from XML, decodes PDF417 barcodes in a PNG image,
/// and writes the decoded text values to a JSON file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Accepts optional command‑line arguments for the XML settings file, image file, and output JSON file.
    /// </summary>
    /// <param name="args">
    /// args[0] – path to the XML file containing BarCodeReader settings (default: "readerSettings.xml").
    /// args[1] – path to the PNG image to decode (default: "barcode.png").
    /// args[2] – path where the JSON output will be saved (default: "decoded.json").
    /// </param>
    static void Main(string[] args)
    {
        // Resolve file paths from arguments or use default values.
        string xmlPath = args.Length > 0 ? args[0] : "readerSettings.xml";
        string imagePath = args.Length > 1 ? args[1] : "barcode.png";
        string jsonPath = args.Length > 2 ? args[2] : "decoded.json";

        // Verify that the XML configuration file exists.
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

        // Import the BarCodeReader settings from the XML file.
        using (BarCodeReader reader = BarCodeReader.ImportFromXml(xmlPath))
        {
            // Assign the image to be processed.
            reader.SetBarCodeImage(imagePath);

            // Restrict decoding to PDF417 symbology.
            reader.SetBarCodeReadType(DecodeType.Pdf417);

            // Perform the barcode recognition.
            BarCodeResult[] results = reader.ReadBarCodes();

            // Collect non‑empty CodeText values.
            List<string> codeTexts = new List<string>();
            foreach (BarCodeResult result in results)
            {
                if (!string.IsNullOrEmpty(result.CodeText))
                {
                    codeTexts.Add(result.CodeText);
                }
            }

            // Serialize the list of decoded texts to formatted JSON.
            string json = JsonSerializer.Serialize(codeTexts, new JsonSerializerOptions { WriteIndented = true });

            // Write the JSON output to the specified file.
            File.WriteAllText(jsonPath, json);

            Console.WriteLine($"Decoded {codeTexts.Count} barcode(s). JSON saved to: {jsonPath}");
        }
    }
}