// Title: Generate Code128 Barcode with Custom Appearance and Save as PNG
// Description: Demonstrates how to create a Code128 barcode, disable filled bars, set the X‑dimension to 5 points, and export the result as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating the use of BarcodeGenerator, EncodeTypes, and BarCodeImageFormat to customize barcode appearance. Typical use cases include generating machine‑readable labels with specific visual settings such as bar fill style and module size. Developers often need to adjust parameters like FilledBars and XDimension to meet printing or design requirements.
// Prompt: Produce a Code128 barcode, set FilledBars false, XDimension 5, and export PNG.
// Tags: code128, barcode generation, filledbars, xdimension, png, aspose.barcode, c#

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a Code128 barcode with custom visual settings and saving it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates output directory, configures the barcode generator,
    /// saves the image, and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Define a temporary folder to store the generated barcode image.
        string outputDir = Path.Combine(Path.GetTempPath(), "AsposeBarcodeDemo");

        // Ensure the directory exists.
        Directory.CreateDirectory(outputDir);

        // Build the full file path for the PNG output.
        string outputPath = Path.Combine(outputDir, "Code128_FilledBarsFalse.png");

        // Initialize the barcode generator for Code128 with the desired data.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Code128, "1234567890"))
        {
            // Disable filled bars to make the bars hollow.
            generator.Parameters.Barcode.FilledBars = false;

            // Set the X-dimension (module width) to 5 points.
            generator.Parameters.Barcode.XDimension.Point = 5f;

            // Save the generated barcode as a PNG image.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved.
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}