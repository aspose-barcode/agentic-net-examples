// Title: Restore BarCodeReader Settings from XML and Decode PDF417 Barcode to JSON
// Description: This example demonstrates loading BarCodeReader configuration from an XML file, applying it to a PNG image, decoding PDF417 barcodes, and persisting the extracted CodeText values as a formatted JSON file.
// Category-Description: The sample belongs to the Aspose.BarCode recognition category, showcasing how to import reader settings via BarCodeReader.ImportFromXml, configure decoding parameters such as DecodeType and Timeout, and process image files. Typical use cases include batch barcode processing, custom reader configurations, and exporting results for downstream systems. Developers often need to adjust settings programmatically, handle recognition exceptions, and serialize results to common formats like JSON.
// Prompt: Restore BarCodeReader settings from supplied XML, then assign a supplied PNG file, set BarCodeReadType to DecodeType.Pdf417 with Timeout=6000 ms, and save decoded CodeText values to JSON.
// Tags: pdf417, barcode recognition, xml settings, json output, aspose.barcode, csharp

using System;
using System.IO;
using System.Collections.Generic;
using System.Text.Json;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Demonstrates importing BarCodeReader settings from XML, decoding PDF417 barcodes in a PNG image,
/// and writing the decoded text values to a JSON file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Accepts optional command‑line arguments for the XML settings file, the image file,
    /// and the JSON output path. Performs the barcode recognition workflow and handles errors.
    /// </summary>
    static void Main(string[] args)
    {
        // Resolve file paths from arguments or use defaults
        string xmlPath = args.Length > 0 ? args[0] : "readerSettings.xml";
        string imagePath = args.Length > 1 ? args[1] : "barcode.png";
        string jsonOutputPath = args.Length > 2 ? args[2] : "decoded.json";

        // Verify that the XML settings file exists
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

        // Import reader settings from the XML configuration
        using (BarCodeReader reader = BarCodeReader.ImportFromXml(xmlPath))
        {
            // Assign the image to the reader and configure decoding parameters
            reader.SetBarCodeImage(imagePath);
            reader.SetBarCodeReadType(DecodeType.Pdf417);
            reader.Timeout = 6000; // milliseconds

            // Collect decoded CodeText values
            List<string> codeTexts = new List<string>();

            try
            {
                // Perform barcode recognition
                BarCodeResult[] results = reader.ReadBarCodes();
                foreach (BarCodeResult result in results)
                {
                    if (!string.IsNullOrEmpty(result.CodeText))
                    {
                        codeTexts.Add(result.CodeText);
                    }
                }
            }
            catch (RecognitionAbortedException ex)
            {
                // Handle recognition timeout or abort scenarios
                Console.WriteLine($"Recognition aborted after {ex.ExecutionTime} ms: {ex.Message}");
            }

            // Serialize the list of CodeText values to formatted JSON
            string json = JsonSerializer.Serialize(codeTexts, new JsonSerializerOptions { WriteIndented = true });
            try
            {
                File.WriteAllText(jsonOutputPath, json);
                Console.WriteLine($"Decoded CodeText values saved to: {jsonOutputPath}");
            }
            catch (Exception ex)
            {
                // Handle file write errors
                Console.WriteLine($"Failed to write JSON file: {ex.Message}");
            }
        }
    }
}