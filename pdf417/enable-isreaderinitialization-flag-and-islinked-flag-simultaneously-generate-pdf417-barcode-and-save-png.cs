// Title: Generate PDF417 barcode with Reader Initialization and Linked flags and save PNG
// Description: Demonstrates how to enable the IsReaderInitialization and IsLinked flags for a PDF417 barcode, generate the barcode image, and save it as a PNG file.
// Category-Description: This example belongs to the barcode generation and recognition category of Aspose.BarCode for .NET. It shows how to configure PDF417‑specific properties, generate a barcode image, and then read back the extended PDF417 metadata using BarCodeReader. Developers working with PDF417 symbology often need to set flags such as IsReaderInitialization and IsLinked to embed additional information for scanners.
// Prompt: Enable IsReaderInitialization flag and IsLinked flag simultaneously, generate PDF417 barcode, and save PNG.
// Tags: pdf417, barcode generation, barcode recognition, png, isreaderinitialization, islinked, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Demonstrates generating a PDF417 barcode with Reader Initialization and Linked flags,
/// saving it as PNG, and reading back the extended properties.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example.
    /// </summary>
    static void Main()
    {
        // Prepare output directory and file path
        string outputFolder = Path.Combine(Directory.GetCurrentDirectory(), "Output");
        Directory.CreateDirectory(outputFolder);
        string outputPath = Path.Combine(outputFolder, "Pdf417ReaderInitLinked.png");

        // Generate PDF417 barcode with specific flags
        using (var generator = new BarcodeGenerator(EncodeTypes.Pdf417, "SampleData"))
        {
            // Set barcode dimensions
            generator.Parameters.Barcode.XDimension.Pixels = 2f;

            // Enable Reader Initialization and Linked flags
            generator.Parameters.Barcode.Pdf417.IsReaderInitialization = true;
            generator.Parameters.Barcode.Pdf417.IsLinked = true;

            // Save the generated barcode as PNG
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Read the saved barcode and display extended PDF417 properties
        using (var reader = new BarCodeReader(outputPath, DecodeType.Pdf417))
        {
            foreach (var result in reader.ReadBarCodes())
            {
                Console.WriteLine($"CodeText: {result.CodeText}");
                Console.WriteLine($"IsReaderInitialization: {result.Extended.Pdf417.IsReaderInitialization}");
                Console.WriteLine($"IsLinked: {result.Extended.Pdf417.IsLinked}");
            }
        }
    }
}