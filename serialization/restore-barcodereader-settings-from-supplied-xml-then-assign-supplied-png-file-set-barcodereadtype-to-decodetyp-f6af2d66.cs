// Title: Restore BarCodeReader Settings from XML and Decode DataMatrix to JSON
// Description: Demonstrates loading BarCodeReader configuration from an XML file, applying it to a PNG image, decoding DataMatrix barcodes, and exporting the extracted CodeText values to a JSON file.
// Category-Description: This example belongs to the Aspose.BarCode barcode reading and configuration category. It showcases the use of BarCodeReader, BarCodeResult, and DecodeType classes to read barcodes from images, with settings imported from XML for flexible configuration. Developers often need to batch‑process images, customize decoding options via XML, and serialize results for downstream systems, making this pattern common in inventory, logistics, and document processing solutions.
// Prompt: Restore BarCodeReader settings from supplied XML, then assign a supplied PNG file, set BarCodeReadType to DecodeType.DataMatrix, and save decoded CodeText values to JSON.
// Tags: datamatrix, barcode-reading, xml-configuration, json-output, aspose.barcode, csharp

using System;
using System.IO;
using System.Collections.Generic;
using System.Text.Json;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Example program that imports BarCodeReader settings from XML, decodes DataMatrix barcodes in a PNG image,
/// and writes the decoded text values to a JSON file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define file paths (adjust as necessary for your environment)
        string xmlPath = "readerSettings.xml";
        string imagePath = "barcode.png";
        string jsonOutputPath = "decoded.json";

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

        // Import BarCodeReader settings from the XML file
        using (BarCodeReader reader = BarCodeReader.ImportFromXml(xmlPath))
        {
            // Assign the PNG image to be processed
            reader.SetBarCodeImage(imagePath);

            // Restrict decoding to DataMatrix symbology
            reader.SetBarCodeReadType(DecodeType.DataMatrix);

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

            // Serialize the list of CodeText strings to a formatted JSON document
            string json = JsonSerializer.Serialize(
                codeTexts,
                new JsonSerializerOptions { WriteIndented = true });

            // Write the JSON output to the specified file
            File.WriteAllText(jsonOutputPath, json);

            Console.WriteLine($"Decoded {codeTexts.Count} barcode(s). JSON saved to {jsonOutputPath}");
        }
    }
}