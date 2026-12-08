// Title: Decode DataMatrix barcode using imported BarCodeReader settings and export to JSON
// Description: Loads BarCodeReader configuration from an XML file, applies it to a PNG image, reads DataMatrix barcodes with an 8‑second timeout, and writes the decoded text values to a JSON file.
// Category-Description: This example is part of the Aspose.BarCode barcode recognition and configuration collection. It shows how to import reader settings from XML, customize the read type and timeout, process an image, and serialize the results. Developers frequently reuse reader configurations, target specific symbologies, and need to export decoded data for downstream processing.
// Prompt: Restore BarCodeReader settings from supplied XML, then assign a supplied PNG file, set BarCodeReadType to DecodeType.DataMatrix with Timeout=8000 ms, and save decoded CodeText values to JSON.
// Tags: barcode, datamatrix, decoding, json, aspose.barcode, configuration, xml, c#

using System;
using System.IO;
using System.Collections.Generic;
using System.Text.Json;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Demonstrates importing BarCodeReader settings from XML, decoding DataMatrix barcodes from an image,
/// and saving the decoded text values to a JSON file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Performs the barcode decoding workflow and writes results to JSON.
    /// </summary>
    static void Main()
    {
        // Paths to the required files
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
            // Assign the image to be processed
            reader.SetBarCodeImage(imagePath);

            // Configure the reader to decode only DataMatrix barcodes
            reader.SetBarCodeReadType(DecodeType.DataMatrix);

            // Set the recognition timeout to 8000 milliseconds
            reader.Timeout = 8000;

            BarCodeResult[] results;
            try
            {
                // Perform barcode recognition
                results = reader.ReadBarCodes();
            }
            catch (RecognitionAbortedException ex)
            {
                // Handle recognition aborts gracefully
                Console.WriteLine($"Recognition aborted: {ex.Message}");
                results = Array.Empty<BarCodeResult>();
            }

            // Collect non‑empty decoded text values
            var codeTexts = new List<string>();
            foreach (var result in results)
            {
                if (!string.IsNullOrEmpty(result.CodeText))
                {
                    codeTexts.Add(result.CodeText);
                }
            }

            // Serialize the list of decoded texts to formatted JSON
            string json = JsonSerializer.Serialize(codeTexts, new JsonSerializerOptions { WriteIndented = true });

            // Write the JSON output to the specified file
            File.WriteAllText(jsonPath, json);
            Console.WriteLine($"Decoded {codeTexts.Count} barcode(s) saved to {jsonPath}");
        }
    }
}