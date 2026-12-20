// Title: Restore BarCodeReader Settings from XML and Decode Aztec Barcode to JSON
// Description: Demonstrates loading BarCodeReader configuration from an XML file, applying it to a PNG image, decoding Aztec symbols, and exporting the extracted CodeText values to a JSON file.
// Category-Description: This example belongs to the Aspose.BarCode reading and decoding category, showcasing how to import reader settings (BarCodeReader.ImportFromXml), configure decoding parameters (SetBarCodeReadType, Timeout) and process images to retrieve barcode data (BarCodeResult). Typical use cases include batch processing of scanned documents, migrating legacy reader configurations, and integrating barcode data into downstream JSON-based workflows. Developers often need to combine configuration import, specific symbology selection, and result serialization, which this sample illustrates.
// Prompt: Restore BarCodeReader settings from supplied XML, then assign a supplied PNG file, set BarCodeReadType to DecodeType.Aztec with Timeout=10000 ms, and save decoded CodeText values to JSON.
// Tags: aztec, barcode, decode, json, aspose.barcode, settings, xml, reader

using System;
using System.IO;
using System.Collections.Generic;
using System.Text.Json;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Example program that imports BarCodeReader settings from XML, decodes Aztec barcodes from an image, and writes the results to a JSON file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Performs the import, decoding, and JSON serialization steps.
    /// </summary>
    static void Main()
    {
        // Define input and output file paths
        string xmlPath = "readerSettings.xml";
        string imagePath = "barcode.png";
        string jsonPath = "result.json";

        // Verify that the XML configuration file exists
        if (!File.Exists(xmlPath))
        {
            Console.WriteLine($"XML file not found: {xmlPath}");
            return;
        }

        // Verify that the barcode image file exists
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

            // Restrict decoding to Aztec symbology
            reader.SetBarCodeReadType(DecodeType.Aztec);

            // Set a timeout of 10 seconds (10000 ms)
            reader.Timeout = 10000;

            BarCodeResult[] results;
            try
            {
                // Perform the barcode recognition
                results = reader.ReadBarCodes();
            }
            catch (RecognitionAbortedException ex)
            {
                // Handle timeout or abort scenarios
                Console.WriteLine($"Recognition aborted after timeout: {ex.Message}");
                return;
            }

            // Collect non‑empty CodeText values from the results
            List<string> codeTexts = new List<string>();
            foreach (BarCodeResult result in results)
            {
                if (!string.IsNullOrEmpty(result.CodeText))
                {
                    codeTexts.Add(result.CodeText);
                }
            }

            // Serialize the list of CodeText strings to formatted JSON
            string json = JsonSerializer.Serialize(codeTexts, new JsonSerializerOptions { WriteIndented = true });

            try
            {
                // Write the JSON output to the specified file
                File.WriteAllText(jsonPath, json);
                Console.WriteLine($"Decoded code texts saved to {jsonPath}");
            }
            catch (Exception ex)
            {
                // Report any file I/O errors
                Console.WriteLine($"Failed to write JSON file: {ex.Message}");
            }
        }
    }
}