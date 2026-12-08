// Title: Generate Code128 barcode PNG with dimensions in inches
// Description: Demonstrates how to create a Code128 barcode, set its size using inches, and save it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating the use of BarcodeGenerator and its Parameters to control image dimensions and module size. Typical use cases include creating printable barcodes with precise physical measurements for packaging, labeling, and inventory systems. Developers often need to specify units, width, height, and X‑dimension when generating barcodes for real‑world applications.
// Prompt: Instantiate BarcodeGenerator, set unit to Inches, specify width and height, and generate a PNG image.
// Tags: code128, barcode generation, png, inches, barcodegenerator, parameters, imagewidth, imageheight

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing.Imaging;

/// <summary>
/// Demonstrates generating a Code128 barcode image with dimensions specified in inches.
/// </summary>
class Program
{
    /// <summary>
    /// Generates the barcode, saves it as PNG, and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Define the full path for the output PNG file
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "barcode.png");

        // Ensure the target directory exists before saving
        string outputDir = Path.GetDirectoryName(outputPath);
        if (!Directory.Exists(outputDir))
        {
            Directory.CreateDirectory(outputDir);
        }

        // Create a BarcodeGenerator for Code128 with the sample text "ASPOSE"
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "ASPOSE"))
        {
            // Set image width and height using inches as the measurement unit
            generator.Parameters.ImageWidth.Inches = 2f;   // 2 inches wide
            generator.Parameters.ImageHeight.Inches = 1f;  // 1 inch tall

            // Set the X dimension (module size) also in inches
            generator.Parameters.Barcode.XDimension.Inches = 0.02f; // 0.02 inches per module

            // Save the generated barcode as a PNG file
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved
        Console.WriteLine($"Barcode image saved to: {outputPath}");
    }
}