// Title: Generate MaxiCode Mode5 barcode using ComplexBarcodeGenerator
// Description: This example creates a MaxiCode barcode in Mode 5, sets a custom message, and saves the result as a PNG file.
// Category-Description: Demonstrates Aspose.BarCode complex barcode generation, focusing on MaxiCode symbology. It shows how to configure MaxiCodeStandardCodetext, adjust generator parameters such as X‑Dimension, and export the image. Developers working with shipping, logistics, or inventory systems often need to produce MaxiCode barcodes for automated scanning and tracking.
// Prompt: Generate Mode5 barcode using MaxiCodeStandardCodetext (Mode = Mode5, Message set) with ComplexBarcodeGenerator, and save as PNG.
// Tags: maxicode, mode5, complexbarcode, barcode generation, png, aspose.barcode, csharp

using System;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.ComplexBarcode;
using Aspose.Drawing;

/// <summary>
/// Demonstrates generating a MaxiCode Mode5 barcode and saving it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates the barcode, configures parameters, and writes the image to disk.
    /// </summary>
    static void Main()
    {
        // Define the output file path.
        string outputPath = "MaxiCodeMode5.png";

        // Initialize MaxiCode codetext with Mode5 and a custom message.
        var codetext = new MaxiCodeStandardCodetext();
        codetext.Mode = MaxiCodeMode.Mode5;
        codetext.Message = "Hello, MaxiCode Mode5!";

        // Create a ComplexBarcodeGenerator using the codetext.
        using (var generator = new ComplexBarcodeGenerator(codetext))
        {
            // Set the X‑Dimension (module size) to 5 pixels.
            generator.Parameters.Barcode.XDimension.Pixels = 5f;

            // Save the generated barcode as a PNG file.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Output the location of the saved barcode image.
        Console.WriteLine($"MaxiCode Mode5 barcode saved to {outputPath}");
    }
}