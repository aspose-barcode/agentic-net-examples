// Title: Generate Code39FullASCII barcode with custom dimensions and save as PNG
// Description: This example creates a Code39FullASCII barcode, sets the X-dimension to 7 points and the wide‑narrow ratio to 4, then saves the image as a PNG file.
// Category-Description: Demonstrates Aspose.BarCode barcode generation for Code39 symbology, covering parameter customization such as XDimension and WideNarrowRatio. Useful for developers needing to produce high‑density Code39 barcodes for labeling, inventory, or tracking systems. The example utilizes BarcodeGenerator, EncodeTypes, and BarCodeImageFormat classes, typical in barcode creation workflows.
// Prompt: Generate a Code39Extended barcode, set XDimension 7, WideNarrowRatio 4, and write PNG.
// Tags: code39, barcode, generation, xdimension, widenarrowratio, png, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a Code39FullASCII barcode with specific dimensions
/// and saves it as a PNG image using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Creates the barcode, configures its parameters,
    /// saves the image to a temporary location, and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Define the output file path in the system's temporary directory.
        string outputPath = Path.Combine(Path.GetTempPath(), "Code39FullASCII.png");

        // Initialize the barcode generator with Code39FullASCII symbology and sample data.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Code39FullASCII, "Sample123"))
        {
            // Set the X-dimension (module width) to 7 points.
            generator.Parameters.Barcode.XDimension.Point = 7f;

            // Set the wide-to-narrow bar ratio to 4.
            generator.Parameters.Barcode.WideNarrowRatio = 4f;

            // Save the generated barcode as a PNG image to the specified path.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}