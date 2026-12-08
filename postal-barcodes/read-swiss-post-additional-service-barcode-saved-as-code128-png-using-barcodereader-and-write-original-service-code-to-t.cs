// Title: Read Swiss Post Additional Service barcode and save service code to text
// Description: Demonstrates how to generate a Swiss Post Additional Service barcode (Code128), read it using BarCodeReader, and write the decoded service code to a text file.
// Category-Description: This example belongs to the Aspose.BarCode generation and recognition category. It showcases the use of BarcodeGenerator for creating Code128 barcodes and BarCodeReader with DecodeType.SwissPostParcel for extracting service codes. Developers working with postal services, logistics, or any scenario requiring barcode creation and decoding will find this pattern useful for automating data extraction and storage.
// Prompt: Read a Swiss Post Additional Service barcode saved as Code128 PNG using BarCodeReader and write original service code to text.
// Tags: barcode, code128, swisspost, barcode generation, barcode recognition, text output, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Example program that generates a Swiss Post Additional Service barcode,
/// reads it back, and writes the decoded service code to a text file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates barcode, reads it, and writes decoded text.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary folder for the generated files
        string tempFolder = Path.Combine(Path.GetTempPath(), "SwissPostAdditionalService_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        // Define paths for the barcode image and the output text file
        string barcodePath = Path.Combine(tempFolder, "service.png");
        string outputPath = Path.Combine(tempFolder, "service.txt");

        // Generate a Swiss Post Additional Service barcode (Code128) with service code "0327"
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "0327"))
        {
            // Set visual parameters: module width and bar height
            generator.Parameters.Barcode.XDimension.Pixels = 2f;
            generator.Parameters.Barcode.BarHeight.Pixels = 40f;
            // Hide the human‑readable text on the image
            generator.Parameters.Barcode.CodeTextParameters.Location = CodeLocation.None;
            // Save the barcode as a PNG file
            generator.Save(barcodePath, BarCodeImageFormat.Png);
        }

        // Verify that the barcode image was successfully created
        if (!File.Exists(barcodePath))
        {
            Console.WriteLine("Failed to create barcode image.");
            return;
        }

        // Read the barcode using the decode type specific to Swiss Post parcels
        using (var reader = new BarCodeReader(barcodePath, DecodeType.SwissPostParcel))
        {
            var results = reader.ReadBarCodes();
            if (results.Length == 0)
            {
                Console.WriteLine("No barcode detected.");
                return;
            }

            // Write each detected code text to the output file
            using (var writer = new StreamWriter(outputPath, false))
            {
                foreach (var result in results)
                {
                    writer.WriteLine(result.CodeText);
                    Console.WriteLine($"Detected service code: {result.CodeText}");
                }
            }
        }

        // Inform the user where the service code was saved
        Console.WriteLine($"Service code written to: {outputPath}");
    }
}