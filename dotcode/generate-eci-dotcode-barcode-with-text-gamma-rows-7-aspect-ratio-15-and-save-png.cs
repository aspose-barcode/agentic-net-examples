// Title: Generate ECI DotCode Barcode and Save as PNG
// Description: Creates a DotCode barcode using ECI encoding with the text 'Gamma', configures rows and aspect ratio, and saves the image as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, demonstrating how to configure DotCode specific parameters such as rows, aspect ratio, and ECI encoding. It uses the BarcodeGenerator class together with EncodeTypes, DotCodeEncodeMode, and ECIEncodings to produce a barcode image. Developers often need to generate DotCode barcodes for high‑density data encoding and require control over layout and character set, making this pattern useful for inventory, tracking, and data‑matrix‑like applications.
// Prompt: Generate an ECI DotCode barcode with text 'Gamma', rows 7, aspect ratio 1.5, and save PNG.
// Tags: dotcode, eci, barcode generation, png, aspose.barcode, encode types, dotcodeencode mode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating an ECI‑encoded DotCode barcode and saving it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Configures barcode parameters, generates the image, and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Determine the full path for the output PNG file in the current working directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "DotCodeGamma.png");

        // Create a BarcodeGenerator for DotCode with the desired text.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.DotCode, "Gamma"))
        {
            // Set the number of rows in the DotCode matrix.
            generator.Parameters.Barcode.DotCode.Rows = 7;

            // Define the aspect ratio (width/height) of the barcode.
            generator.Parameters.Barcode.DotCode.AspectRatio = 1.5f;

            // Choose ECI (Extended Channel Interpretation) encoding mode.
            generator.Parameters.Barcode.DotCode.EncodeMode = DotCodeEncodeMode.ECI;

            // Specify the character set for ECI encoding (UTF‑8 in this case).
            generator.Parameters.Barcode.DotCode.ECIEncoding = ECIEncodings.UTF8;

            // Save the generated barcode as a PNG image to the specified path.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"DotCode barcode saved to: {outputPath}");
    }
}