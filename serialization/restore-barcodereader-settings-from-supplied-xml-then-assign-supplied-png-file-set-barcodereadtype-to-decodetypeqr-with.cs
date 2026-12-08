// Title: Decode QR Code from Image Using Imported BarCodeReader Settings and Export to JSON
// Description: This example loads BarCodeReader configuration from an XML file, applies it to a PNG image, decodes QR barcodes with a 4‑second timeout, and writes the extracted CodeText values to a formatted JSON file.
// Category-Description: Demonstrates Aspose.BarCode barcode recognition workflows, focusing on importing reader settings from XML, configuring decoding parameters, and exporting results. It showcases the BarCodeReader, BarCodeResult, and DecodeType classes, which are commonly used for batch processing of images, custom timeout handling, and integration with downstream data formats. Developers often need to reuse reader configurations and serialize decoded data for reporting or further processing.
// Prompt: Restore BarCodeReader settings from supplied XML, then assign a supplied PNG file, set BarCodeReadType to DecodeType.QR with Timeout=4000 ms, and save decoded CodeText values to JSON.
// Tags: barcode, qr, decode, json, aspose.barcode, reader, xml, settings, timeout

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
    /// Entry point. Accepts optional command‑line arguments for the XML settings file, image file, and JSON output path.
    /// </summary>
    /// <param name="args">[0] XML path, [1] image path, [2] JSON output path.</param>
    static void Main(string[] args)
    {
        // Resolve file paths from command‑line arguments or use defaults.
        string xmlPath = args.Length > 0 ? args[0] : "readerSettings.xml";
        string imagePath = args.Length > 1 ? args[1] : "barcode.png";
        string jsonOutputPath = args.Length > 2 ? args[2] : "decoded.json";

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

        // Collection to hold decoded text values.
        List<string> decodedTexts = new List<string>();

        // Import reader settings from the XML file.
        using (BarCodeReader reader = BarCodeReader.ImportFromXml(xmlPath))
        {
            // Assign the image to be processed.
            reader.SetBarCodeImage(imagePath);

            // Configure the reader to decode only QR codes.
            reader.SetBarCodeReadType(DecodeType.QR);

            // Set a timeout of 4000 milliseconds.
            reader.Timeout = 4000;

            try
            {
                // Perform barcode recognition.
                BarCodeResult[] results = reader.ReadBarCodes();

                // Extract CodeText from each result.
                foreach (BarCodeResult result in results)
                {
                    decodedTexts.Add(result.CodeText);
                }
            }
            catch (RecognitionAbortedException ex)
            {
                // Handle timeout or abort scenarios.
                Console.WriteLine($"Recognition aborted after timeout: {ex.Message}");
            }
        }

        // Serialize the decoded texts to a formatted JSON file.
        try
        {
            string json = JsonSerializer.Serialize(decodedTexts, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(jsonOutputPath, json);
            Console.WriteLine($"Decoded code texts saved to: {jsonOutputPath}");
        }
        catch (Exception ex)
        {
            // Report any errors that occur during JSON writing.
            Console.WriteLine($"Failed to write JSON: {ex.Message}");
        }
    }
}