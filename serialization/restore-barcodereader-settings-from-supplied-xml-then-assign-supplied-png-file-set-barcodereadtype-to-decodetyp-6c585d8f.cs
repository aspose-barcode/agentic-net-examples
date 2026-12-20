// Title: Restore BarCodeReader Settings from XML and Decode DataMatrix Barcode to JSON
// Description: This example loads BarCodeReader configuration from an XML file, applies it to a PNG image, decodes DataMatrix barcodes, and writes the extracted CodeText values to a JSON file.
// Category-Description: Demonstrates Aspose.BarCode barcode reading configuration and decoding workflows. It showcases the BarCodeReader class for importing settings from XML, setting image sources, selecting specific DecodeType values, and handling recognition results. Typical use cases include batch processing of scanned images, custom reader configurations, and exporting decoded data for downstream systems. Developers often need to adjust timeouts, select symbologies, and serialize results, which this example illustrates.
// Prompt: Restore BarCodeReader settings from supplied XML, then assign a supplied PNG file, set BarCodeReadType to DecodeType.DataMatrix with Timeout=8000 ms, and save decoded CodeText values to JSON.
// Tags: barcode, datamatrix, decode, xml, json, aspose.barcode, reader, configuration

using System;
using System.IO;
using System.Collections.Generic;
using System.Text.Json;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Example program that imports BarCodeReader settings from XML, decodes DataMatrix barcodes from a PNG image,
/// and writes the decoded text values to a JSON file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Paths to the required files.
        string xmlPath = "readerSettings.xml";
        string pngPath = "barcode.png";
        string jsonPath = "decoded.json";

        // Verify that the XML configuration file exists.
        if (!File.Exists(xmlPath))
        {
            Console.WriteLine($"XML file not found: {xmlPath}");
            return;
        }

        // Verify that the PNG image file exists.
        if (!File.Exists(pngPath))
        {
            Console.WriteLine($"PNG file not found: {pngPath}");
            return;
        }

        // Collection to hold decoded CodeText values.
        List<string> codeTexts = new List<string>();

        // Import reader settings from the XML file.
        using (BarCodeReader reader = BarCodeReader.ImportFromXml(xmlPath))
        {
            // Assign the PNG image to the reader.
            reader.SetBarCodeImage(pngPath);

            // Restrict decoding to DataMatrix symbology.
            reader.SetBarCodeReadType(DecodeType.DataMatrix);

            // Set the recognition timeout to 8000 milliseconds.
            reader.Timeout = 8000;

            try
            {
                // Perform barcode recognition.
                BarCodeResult[] results = reader.ReadBarCodes();

                // Extract non‑empty CodeText values.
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
                // Handle cases where recognition is aborted (e.g., timeout).
                Console.WriteLine($"Recognition aborted: {ex.Message}");
            }
        }

        // Serialize the list of decoded texts to a JSON file.
        using (FileStream fs = new FileStream(jsonPath, FileMode.Create, FileAccess.Write, FileShare.None))
        {
            JsonSerializer.Serialize(fs, codeTexts);
        }

        // Inform the user of the operation result.
        Console.WriteLine($"Decoded {codeTexts.Count} barcode(s). JSON saved to {jsonPath}");
    }
}