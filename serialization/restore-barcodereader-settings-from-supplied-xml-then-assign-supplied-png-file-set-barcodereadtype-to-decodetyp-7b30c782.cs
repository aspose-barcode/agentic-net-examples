// Title: Decode Aztec Barcodes from Image Using Imported Reader Settings and Export to JSON
// Description: Demonstrates how to import BarCodeReader configuration from an XML file, apply it to a PNG image, decode Aztec symbols, and write the extracted CodeText values to a JSON file.
// Category-Description: This example belongs to the Aspose.BarCode barcode reading and decoding category. It shows how to use BarCodeReader.ImportFromXml, configure decoding type with DecodeType, adjust QualitySettings, and serialize results with System.Text.Json. Developers working with barcode recognition often need to reuse reader settings, target specific symbologies, and export decoded data for further processing.
// Prompt: Restore BarCodeReader settings from supplied XML, then assign a supplied PNG file, set BarCodeReadType to DecodeType.Aztec using QualitySettings.HighQuality, and save decoded CodeText values to JSON.
// Tags: aztec,barcode,decoding,json,aspose.barcode,readersettings,qualitysettings,importfromxml

using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Example program that imports barcode reader settings from XML, decodes Aztec barcodes from a PNG image,
/// and writes the decoded text values to a JSON file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    /// <param name="args">
    /// Optional command‑line arguments:
    /// args[0] – path to the XML settings file (default: "readerSettings.xml"),
    /// args[1] – path to the PNG image file (default: "barcode.png"),
    /// args[2] – path for the JSON output file (default: "decodedResults.json").
    /// </param>
    static void Main(string[] args)
    {
        // ----------------------------------------------------------------------
        // Resolve file paths, using defaults when arguments are not supplied.
        // ----------------------------------------------------------------------
        string xmlPath = args.Length > 0 ? args[0] : "readerSettings.xml";
        string imagePath = args.Length > 1 ? args[1] : "barcode.png";
        string jsonOutputPath = args.Length > 2 ? args[2] : "decodedResults.json";

        // -------------------------------------------------
        // Verify that the required input files exist.
        // -------------------------------------------------
        if (!File.Exists(xmlPath))
        {
            Console.WriteLine($"XML file not found: {xmlPath}");
            return;
        }

        if (!File.Exists(imagePath))
        {
            Console.WriteLine($"Image file not found: {imagePath}");
            return;
        }

        // -------------------------------------------------
        // Prepare a collection to hold decoded text values.
        // -------------------------------------------------
        List<string> decodedTexts = new List<string>();

        // -------------------------------------------------
        // Import reader settings from XML and configure the reader.
        // -------------------------------------------------
        using (BarCodeReader reader = BarCodeReader.ImportFromXml(xmlPath))
        {
            // Assign the image to be processed.
            reader.SetBarCodeImage(imagePath);

            // Restrict decoding to Aztec symbology.
            reader.SetBarCodeReadType(DecodeType.Aztec);

            // Use high‑quality processing for better accuracy.
            reader.QualitySettings = QualitySettings.HighQuality;

            // -------------------------------------------------
            // Perform the decoding operation.
            // -------------------------------------------------
            BarCodeResult[] results = reader.ReadBarCodes();
            foreach (BarCodeResult result in results)
            {
                decodedTexts.Add(result.CodeText);
            }
        }

        // -------------------------------------------------
        // Serialize the decoded texts to a formatted JSON file.
        // -------------------------------------------------
        try
        {
            string json = JsonSerializer.Serialize(decodedTexts, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(jsonOutputPath, json);
            Console.WriteLine($"Decoded code texts saved to: {jsonOutputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Failed to write JSON file: {ex.Message}");
        }
    }
}