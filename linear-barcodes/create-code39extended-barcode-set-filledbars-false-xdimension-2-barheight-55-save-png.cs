// Title: Generate Code39Extended Barcode with Custom Appearance and Save as PNG
// Description: Demonstrates creating a Code39Extended (Full ASCII) barcode, disabling filled bars, setting X‑dimension and bar height, and saving the result as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating how to configure visual properties of a barcode using the BarcodeGenerator class. Typical use cases include customizing bar width, height, and fill style for printing or embedding in documents. Developers often need to adjust these parameters to meet scanning requirements or branding guidelines.
// Prompt: Create a Code39Extended barcode, set FilledBars false, XDimension 2, BarHeight 55, save PNG.
// Tags: code39, code39extended, barcode, generation, filledbars, xdimension, barheight, png, aspose.barcode

using System;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a Code39Extended barcode with specific visual settings
/// and saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define the output file name.
        const string outputPath = "code39.png";

        // Create a BarcodeGenerator for Code39FullASCII (Code39Extended) with the desired text.
        using (var generator = new BarcodeGenerator(EncodeTypes.Code39FullASCII, "ASPOSE"))
        {
            // Disable filled bars to produce a non‑filled (hollow) barcode.
            generator.Parameters.Barcode.FilledBars = false;

            // Set the X dimension (module width) to 2 points.
            generator.Parameters.Barcode.XDimension.Point = 2f;

            // Set the bar height to 55 pixels.
            generator.Parameters.Barcode.BarHeight.Pixels = 55f;

            // Save the generated barcode image as a PNG file.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved.
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}