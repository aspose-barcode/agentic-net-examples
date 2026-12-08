// Title: Micro PDF417 Barcode Generation with Code128 Emulation and Detection
// Description: Demonstrates generating a Micro PDF417 barcode with the Code128 emulation flag enabled, saving it as PNG, and then reading the barcode to verify the flag.
// Category-Description: This example belongs to the Aspose.BarCode generation and recognition category. It showcases the use of BarcodeGenerator to create a Micro PDF417 symbol with Code128 emulation, and BarCodeReader to decode the symbol and inspect the IsCode128Emulation property. Developers working with advanced PDF417 features, such as emulating Code128 data, can use this pattern for encoding, outputting, and validating barcodes in .NET applications.
// Prompt: Identify Micro PDF417 Code128 emulation flag and handle accordingly in processing logic.
// Tags: micro pdf417, code128 emulation, barcode generation, barcode recognition, aspose.barcode, png output

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;

/// <summary>
/// Example program that creates a Micro PDF417 barcode with Code128 emulation,
/// saves it to a PNG file, reads it back, and demonstrates handling based on the
/// IsCode128Emulation flag.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Executes the generation, verification, and optional cleanup steps.
    /// </summary>
    static void Main()
    {
        // --------------------------------------------------------------------
        // Prepare output file path
        // --------------------------------------------------------------------
        string outputPath = Path.Combine(Path.GetTempPath(), "MicroPdf417_Code128Emulation.png");
        string outputDir = Path.GetDirectoryName(outputPath);
        if (!Directory.Exists(outputDir))
        {
            Directory.CreateDirectory(outputDir);
        }

        // --------------------------------------------------------------------
        // Generate Micro PDF417 barcode with Code128 emulation flag enabled
        // --------------------------------------------------------------------
        using (var generator = new BarcodeGenerator(EncodeTypes.MicroPdf417, "123456789012345678"))
        {
            // Set barcode visual parameters
            generator.Parameters.Barcode.XDimension.Pixels = 2f;

            // Enable Code128 emulation for Micro PDF417
            generator.Parameters.Barcode.Pdf417.IsCode128Emulation = true;

            // Save the generated barcode as a PNG image
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // --------------------------------------------------------------------
        // Verify that the barcode image file was created successfully
        // --------------------------------------------------------------------
        if (!File.Exists(outputPath))
        {
            Console.WriteLine("Failed to create barcode image.");
            return;
        }

        // --------------------------------------------------------------------
        // Read the barcode from the image and inspect the Code128 emulation flag
        // --------------------------------------------------------------------
        using (var reader = new BarCodeReader(outputPath, DecodeType.MicroPdf417))
        {
            bool anyFound = false;
            foreach (BarCodeResult result in reader.ReadBarCodes())
            {
                anyFound = true;
                Console.WriteLine($"CodeText: {result.CodeText}");
                Console.WriteLine($"IsCode128Emulation: {result.Extended.Pdf417.IsCode128Emulation}");

                if (result.Extended.Pdf417.IsCode128Emulation)
                {
                    Console.WriteLine("Detected Code128 emulation mode. Handling accordingly.");
                    // Place custom handling logic here
                }
                else
                {
                    Console.WriteLine("Code128 emulation not set.");
                }
            }

            if (!anyFound)
            {
                Console.WriteLine("No barcode detected in the image.");
            }
        }

        // --------------------------------------------------------------------
        // Clean up the generated file (optional)
        // --------------------------------------------------------------------
        try
        {
            File.Delete(outputPath);
        }
        catch
        {
            // Ignore any cleanup errors
        }
    }
}