// Title: Create Code128 barcode with 30% width reduction and verify readability
// Description: Demonstrates generating a Code128 barcode with a 30 percent width reduction using Aspose.BarCode, saving it as PNG, and confirming that a scanner can decode it.
// Category-Description: This example belongs to the Aspose.BarCode generation and recognition category. It showcases the use of BarcodeGenerator to customize barcode dimensions (XDimension and BarWidthReduction) and BarCodeReader to validate that the produced image can be read by typical scanners. Developers working with barcode creation, image output formats, and post‑generation verification will find these patterns useful.
// Prompt: Create a barcode with width reduction set to 30 percent and verify scanner readability.
// Tags: code128, width-reduction, barcode-generation, barcode-recognition, png, aspose.barcode, csharp

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Demonstrates creating a Code128 barcode with width reduction and verifying its readability.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates the barcode, saves it, and checks scanner readability.
    /// </summary>
    static void Main()
    {
        // --------------------------------------------------------------------
        // Prepare a unique temporary folder for the output image
        // --------------------------------------------------------------------
        string outputFolder = Path.Combine(Path.GetTempPath(), "BarcodeDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(outputFolder);

        // --------------------------------------------------------------------
        // Define barcode content and target file path
        // --------------------------------------------------------------------
        string codeText = "ASPOSE123";
        string barcodePath = Path.Combine(outputFolder, "Code128_30PercentReduction.png");

        // --------------------------------------------------------------------
        // Generate a Code128 barcode with a 30% width reduction
        //   - XDimension set to 10 pixels (module width)
        //   - BarWidthReduction set to 3 pixels (~30% of XDimension)
        // --------------------------------------------------------------------
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, codeText))
        {
            generator.Parameters.Barcode.XDimension.Pixels = 10;
            generator.Parameters.Barcode.BarWidthReduction.Pixels = 3; // approx 30%
            generator.Save(barcodePath, BarCodeImageFormat.Png);
        }

        // --------------------------------------------------------------------
        // Verify that the barcode image was created successfully
        // --------------------------------------------------------------------
        if (!File.Exists(barcodePath))
        {
            Console.WriteLine("Failed to create barcode image.");
            return;
        }

        // --------------------------------------------------------------------
        // Attempt to read the barcode using Aspose.BarCode's recognizer
        // --------------------------------------------------------------------
        bool readable = false;
        using (var reader = new BarCodeReader(barcodePath, DecodeType.Code128))
        {
            var results = reader.ReadBarCodes();
            if (results != null && results.Length > 0 && results[0].CodeText == codeText)
            {
                readable = true;
            }
        }

        // --------------------------------------------------------------------
        // Output the results
        // --------------------------------------------------------------------
        Console.WriteLine($"Barcode saved to: {barcodePath}");
        Console.WriteLine($"Scanner readability verification: {(readable ? "Success" : "Failed")}");
    }
}