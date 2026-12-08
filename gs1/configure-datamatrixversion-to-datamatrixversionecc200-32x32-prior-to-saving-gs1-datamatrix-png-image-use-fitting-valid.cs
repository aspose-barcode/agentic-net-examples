// Title: Generate GS1 DataMatrix PNG with specific version
// Description: Demonstrates how to generate a GS1 DataMatrix barcode, set the DataMatrix version to ECC200 32x32, and save it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating the use of BarcodeGenerator with EncodeTypes.GS1DataMatrix. It shows how to configure barcode parameters such as XDimension and DataMatrix.Version, a common requirement when creating fixed‑size DataMatrix symbols for inventory or logistics applications. Developers often need to produce GS1‑compliant DataMatrix images for labeling, scanning, and data exchange.
// Prompt: Configure DataMatrix.Version to DataMatrixVersion.ECC200_32x32 prior to saving the GS1 DataMatrix PNG image. Use a fitting valid GS1 payload.
// Tags: datamatrix, gs1, barcode generation, png, aspose.barcode, versioning

using System;
using System.IO;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that creates a GS1 DataMatrix barcode, configures its version,
/// and saves the result as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define the full path for the output PNG file.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "gs1datamatrix.png");

        // Initialize the barcode generator with GS1 DataMatrix symbology and a valid GS1 payload.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.GS1DataMatrix, "(01)12345678901231(21)ASPOSE"))
        {
            // Set the module size (X dimension) in pixels.
            generator.Parameters.Barcode.XDimension.Pixels = 8f;

            // Specify the DataMatrix version to force a 32x32 ECC200 symbol.
            generator.Parameters.Barcode.DataMatrix.Version = DataMatrixVersion.ECC200_32x32;

            // Save the generated barcode as a PNG image to the specified path.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"GS1 DataMatrix barcode saved to: {outputPath}");
    }
}