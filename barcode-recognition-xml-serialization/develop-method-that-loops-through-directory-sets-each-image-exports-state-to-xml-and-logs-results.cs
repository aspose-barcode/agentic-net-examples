// Title: Batch QR Code Generation, Recognition, and XML Export
// Description: Demonstrates generating multiple QR code images, reading them, exporting the recognition state to XML, and logging the results.
// Category-Description: This example belongs to the Aspose.BarCode batch processing category, showcasing how to use BarcodeGenerator for image creation, BarCodeReader for decoding, and ExportToXml for persisting recognition state. Typical use cases include automated barcode validation pipelines, bulk scanning, and audit logging where developers need to generate, read, and archive barcode data programmatically.
// Prompt: Develop a method that loops through a directory, sets each image, exports state to XML, and logs results.
// Tags: qr, barcode generation, barcode recognition, xml export, aspose.barcode, barcodegenerator, barcodereader

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Demonstrates batch generation of QR codes, reading them, exporting recognition state to XML, and logging outcomes.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that creates temporary QR code images, processes each with a reader, exports XML, and logs results.
    /// </summary>
    static void Main()
    {
        // Create a dedicated temporary folder for generated barcode images
        string tempFolder = Path.Combine(Path.GetTempPath(), "BarcodeBatch_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        // Sample data that will be encoded into QR codes
        List<string> sampleTexts = new List<string> { "Sample1", "Sample2", "Sample3", "Sample4", "Sample5" };
        List<string> generatedFiles = new List<string>();

        // --------------------------------------------------------------------
        // Generate QR barcode images and store their file paths
        // --------------------------------------------------------------------
        foreach (string text in sampleTexts)
        {
            string imagePath = Path.Combine(tempFolder, $"{text}.png");
            using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.QR, text))
            {
                // Set QR code module size (pixel dimension)
                generator.Parameters.Barcode.XDimension.Pixels = 4f;
                // Save the generated barcode as a PNG image
                generator.Save(imagePath, BarCodeImageFormat.Png);
            }
            generatedFiles.Add(imagePath);
        }

        // --------------------------------------------------------------------
        // Process each generated image: read barcodes, export state to XML, and log results
        // --------------------------------------------------------------------
        foreach (string filePath in generatedFiles)
        {
            if (!File.Exists(filePath))
            {
                Console.WriteLine($"File not found: {filePath}");
                continue;
            }

            try
            {
                using (BarCodeReader reader = new BarCodeReader(filePath, DecodeType.AllSupportedTypes))
                {
                    // Optional: configure reader to ignore FNC characters
                    reader.BarcodeSettings.StripFNC = true;

                    // Perform barcode detection and decoding
                    BarCodeResult[] results = reader.ReadBarCodes();

                    // Export the full recognition state to an XML file alongside the image
                    string xmlPath = Path.ChangeExtension(filePath, ".xml");
                    reader.ExportToXml(xmlPath);

                    // Log processing summary and detailed results
                    Console.WriteLine($"Processed '{Path.GetFileName(filePath)}': {results.Length} barcode(s) found. XML saved as '{Path.GetFileName(xmlPath)}'.");
                    foreach (BarCodeResult result in results)
                    {
                        Console.WriteLine($"  Type: {result.CodeTypeName}, Text: {result.CodeText}");
                    }
                }
            }
            catch (ArgumentException ex)
            {
                // Handles image loading failures or unsupported formats
                Console.WriteLine($"Warning: Skipping file '{Path.GetFileName(filePath)}' due to error: {ex.Message}");
            }
        }

        // --------------------------------------------------------------------
        // Cleanup (optional): delete temporary files and folder
        // --------------------------------------------------------------------
        // foreach (string file in Directory.GetFiles(tempFolder)) File.Delete(file);
        // Directory.Delete(tempFolder);
    }
}