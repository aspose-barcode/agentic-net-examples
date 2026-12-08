// Title: Restore BarCodeReader settings from XML and decode Aztec barcode to JSON
// Description: Demonstrates how to export BarCodeReader settings to XML, import them back, assign a PNG image, decode an Aztec barcode, and write the decoded text to a JSON file.
// Category-Description: This example belongs to the Aspose.BarCode reading and configuration category. It shows how to use BarCodeReader, ExportToXml, ImportFromXml, SetBarCodeReadType, and SetBarCodeImage to configure barcode decoding. Developers often need to persist reader settings, apply them to different images, and serialize results, such as converting decoded CodeText values to JSON for downstream processing.
// Prompt: Restore BarCodeReader settings from supplied XML, then assign a supplied PNG file, set BarCodeReadType to DecodeType.Aztec, and save decoded CodeText values to JSON.
// Tags: aztec, barcode, decode, json, xml, settings, aspose.barcode, csharp

using System;
using System.IO;
using System.Collections.Generic;
using System.Text.Json;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Example program that demonstrates exporting and importing BarCodeReader settings,
/// decoding an Aztec barcode from a PNG image, and saving the decoded text to a JSON file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Performs the full workflow from barcode generation to JSON output.
    /// </summary>
    static void Main()
    {
        // --------------------------------------------------------------------
        // Prepare a temporary working directory for all generated files.
        // --------------------------------------------------------------------
        string tempDir = Path.Combine(Path.GetTempPath(), "BarcodeDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempDir);

        // Define file paths for the PNG image, XML settings, and JSON result.
        string pngPath = Path.Combine(tempDir, "barcode.png");
        string xmlPath = Path.Combine(tempDir, "readerSettings.xml");
        string jsonPath = Path.Combine(tempDir, "result.json");

        // --------------------------------------------------------------------
        // Generate a sample Aztec barcode image and save it as PNG.
        // --------------------------------------------------------------------
        using (var generator = new BarcodeGenerator(EncodeTypes.Aztec, "SampleData"))
        {
            generator.Save(pngPath, BarCodeImageFormat.Png);
        }

        // --------------------------------------------------------------------
        // Create a BarCodeReader, configure it for Aztec decoding, and export its settings to XML.
        // --------------------------------------------------------------------
        using (var writerReader = new BarCodeReader())
        {
            writerReader.SetBarCodeReadType(DecodeType.Aztec);
            writerReader.ExportToXml(xmlPath);
        }

        // --------------------------------------------------------------------
        // Import the previously saved reader settings, assign the PNG image,
        // set the read type again (ensuring correct configuration), and decode.
        // --------------------------------------------------------------------
        using (var reader = BarCodeReader.ImportFromXml(xmlPath))
        {
            if (!File.Exists(pngPath))
            {
                Console.WriteLine($"Image file not found: {pngPath}");
                return;
            }

            // Associate the image file with the reader.
            reader.SetBarCodeImage(pngPath);

            // Explicitly set the decode type to Aztec (matching the generated barcode).
            reader.SetBarCodeReadType(DecodeType.Aztec);

            // Perform the decoding operation.
            BarCodeResult[] results = reader.ReadBarCodes();

            // Collect all decoded CodeText values.
            var codeTexts = new List<string>();
            foreach (BarCodeResult result in results)
            {
                codeTexts.Add(result.CodeText);
            }

            // Serialize the list of decoded texts to a formatted JSON string.
            string json = JsonSerializer.Serialize(codeTexts, new JsonSerializerOptions { WriteIndented = true });

            // Write the JSON output to the designated file.
            File.WriteAllText(jsonPath, json);

            // Output the JSON to the console for verification.
            Console.WriteLine("Decoded CodeText values saved to JSON:");
            Console.WriteLine(json);
        }

        // --------------------------------------------------------------------
        // Optional cleanup: delete the temporary directory and its contents.
        // Uncomment the line below to enable automatic cleanup.
        // --------------------------------------------------------------------
        // Directory.Delete(tempDir, true);
    }
}