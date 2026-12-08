// Title: Barcode generation, XML state export/import, and automated processing example
// Description: Demonstrates creating barcode images, exporting the BarCodeReader state to XML, importing that state, and reading barcodes from the generated images.
// Category-Description: This example belongs to the Aspose.BarCode state management category, showcasing how to use BarcodeGenerator, BarCodeReader, and their XML export/import features. Developers often need to persist reader configurations, share them across services, or automate batch processing of barcode images; this snippet illustrates typical use cases such as generating barcodes, saving reader settings, and later reusing them for recognition tasks.
// Prompt: Develop a background service that monitors a folder, imports XML states, and processes pending barcode images automatically.
// Tags: barcode generation, barcode recognition, xml export, xml import, state management, aspose.barcode, code128, qr, datamatrix

using System;
using System.Collections.Generic;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;

/// <summary>
/// Demonstrates barcode generation, exporting reader state to XML, importing the state, and processing images.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that creates sample barcodes, saves reader settings to XML, and reads the barcodes using imported state.
    /// </summary>
    static void Main()
    {
        // Create a dedicated working folder in the temp directory
        string workDir = Path.Combine(Path.GetTempPath(), "BarcodeService_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(workDir);

        // Define sample barcode specifications (type, text, output file name)
        var samples = new List<(BaseEncodeType encode, string text, string fileName)>
        {
            (EncodeTypes.Code128, "ABC123", "code128.png"),
            (EncodeTypes.QR, "https://example.com", "qr.png"),
            (EncodeTypes.DataMatrix, "DM12345", "datamatrix.png")
        };

        var xmlFiles = new List<string>();

        // Generate barcode images and corresponding XML state files
        foreach (var (encode, text, fileName) in samples)
        {
            string imagePath = Path.Combine(workDir, fileName);
            string xmlPath = Path.Combine(workDir, Path.GetFileNameWithoutExtension(fileName) + ".xml");

            // Generate barcode image using BarcodeGenerator
            using (var generator = new BarcodeGenerator(encode, text))
            {
                generator.Save(imagePath, BarCodeImageFormat.Png);
            }

            // Create a BarCodeReader, configure settings, and export its state to XML
            using (var reader = new BarCodeReader())
            {
                reader.BarcodeSettings.StripFNC = true;
                reader.QualitySettings.XDimension = XDimensionMode.Small;
                reader.ExportToXml(xmlPath);
            }

            xmlFiles.Add(xmlPath);
        }

        // Process each XML state file: import state, assign image, and read barcodes
        foreach (string xmlPath in xmlFiles)
        {
            if (!File.Exists(xmlPath))
            {
                Console.WriteLine($"XML state file not found: {xmlPath}");
                continue;
            }

            // Derive the corresponding image path from the XML file name
            string imagePath = Path.Combine(workDir, Path.GetFileNameWithoutExtension(xmlPath) + ".png");
            if (!File.Exists(imagePath))
            {
                Console.WriteLine($"Image file not found for XML '{xmlPath}': {imagePath}");
                continue;
            }

            // Import reader state from XML
            using (var reader = BarCodeReader.ImportFromXml(xmlPath))
            {
                // Assign the barcode image to the imported reader
                reader.SetBarCodeImage(imagePath);

                // Attempt to read barcodes using all supported types
                BarCodeResult[] results;
                try
                {
                    results = reader.ReadBarCodes();
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error reading barcode from '{imagePath}': {ex.Message}");
                    continue;
                }

                Console.WriteLine($"Processing '{Path.GetFileName(imagePath)}':");
                if (results.Length == 0)
                {
                    Console.WriteLine("  No barcodes detected.");
                }
                else
                {
                    foreach (BarCodeResult result in results)
                    {
                        Console.WriteLine($"  Type: {result.CodeTypeName}, Text: {result.CodeText}, Quality: {result.ReadingQuality}");
                    }
                }
            }
        }

        // Optional cleanup: delete the temporary working directory
        // Directory.Delete(workDir, true);
    }
}