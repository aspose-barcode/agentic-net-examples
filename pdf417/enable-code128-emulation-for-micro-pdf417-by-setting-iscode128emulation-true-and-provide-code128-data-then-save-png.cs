// Title: Micro PDF417 Barcode Generation with Code128 Emulation
// Description: Demonstrates how to generate a Micro PDF417 barcode that emulates Code128 data and save it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation and recognition category, focusing on Micro PDF417 symbology. It showcases the use of BarcodeGenerator, setting Pdf417 parameters such as IsCode128Emulation, and reading back the barcode with BarCodeReader. Developers working with compact 2D barcodes often need to embed Code128 data within Micro PDF417 for compatibility with legacy systems.
// Prompt: Enable Code128 emulation for Micro PDF417 by setting IsCode128Emulation true and provide Code128 data, then save PNG.
// Tags: micro pdf417,code128 emulation,barcode generation,barcode recognition,png output,aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Example program that creates a Micro PDF417 barcode with Code128 emulation,
/// saves it as a PNG file, and then reads back the barcode to display its metadata.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates the barcode, saves it, and reads it back.
    /// </summary>
    static void Main()
    {
        // Define output directory and ensure it exists
        string outputDir = Path.Combine(Path.GetTempPath(), "MicroPdf417Demo");
        Directory.CreateDirectory(outputDir);

        // Full path for the generated PNG image
        string outputPath = Path.Combine(outputDir, "MicroPdf417_Code128Emulation.png");

        // ------------------------------------------------------------
        // Create Micro PDF417 barcode with Code128 emulation and save it
        // ------------------------------------------------------------
        using (var generator = new BarcodeGenerator(EncodeTypes.MicroPdf417, "Aspose.Barcode"))
        {
            // Set barcode visual density (pixel size of a module)
            generator.Parameters.Barcode.XDimension.Pixels = 2;

            // Enable Code128 emulation for Micro PDF417
            generator.Parameters.Barcode.Pdf417.IsCode128Emulation = true;

            // Save the generated barcode as a PNG image
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // ------------------------------------------------------------
        // Read back the saved barcode and display its metadata
        // ------------------------------------------------------------
        using (var generator = new BarcodeGenerator(EncodeTypes.MicroPdf417, "Aspose.Barcode"))
        {
            // Ensure the same emulation setting is applied for reading
            generator.Parameters.Barcode.Pdf417.IsCode128Emulation = true;

            // Generate the barcode image in memory and decode it
            using (var reader = new BarCodeReader(generator.GenerateBarCodeImage(), DecodeType.MicroPdf417))
            {
                foreach (BarCodeResult result in reader.ReadBarCodes())
                {
                    // Output decoded text and emulation flag
                    Console.WriteLine("CodeText: " + result.CodeText);
                    Console.WriteLine("IsCode128Emulation: " + result.Extended.Pdf417.IsCode128Emulation);
                }
            }
        }

        // Inform the user where the barcode image was saved
        Console.WriteLine("Barcode saved to: " + outputPath);
    }
}