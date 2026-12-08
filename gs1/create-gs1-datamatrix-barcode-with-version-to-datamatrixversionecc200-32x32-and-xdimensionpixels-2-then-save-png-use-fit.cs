// Title: Create a GS1 DataMatrix barcode with specific version and X-dimension
// Description: Demonstrates how to generate a GS1 DataMatrix barcode using Aspose.BarCode, set a 32x32 ECC200 version and a 2‑pixel X‑dimension, then save it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, focusing on GS1 DataMatrix symbology. It showcases the use of BarcodeGenerator, EncodeTypes, and DataMatrixVersion classes to configure barcode parameters such as XDimension and version. Developers commonly need to create GS1‑compliant DataMatrix codes for product identification, serialization, and supply‑chain applications, and this snippet provides a quick reference for those scenarios.
// Prompt: Create a GS1 DataMatrix barcode with Version to DataMatrixVersion.ECC200_32x32 and XDimension.Pixels 2, then save PNG. Use a fitting valid GS1 payload.
// Tags: gs1, datamatrix, barcode, generation, png, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a GS1 DataMatrix barcode with a specific version and X‑dimension, then saving it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates the barcode and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Define the full path for the output PNG file
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "Gs1DataMatrix.png");

        // GS1 payload containing a GTIN-14 (Application Identifier 01) and a serial number (Application Identifier 21)
        string gs1CodeText = "(01)12345678901231(21)ASPOSE";

        // Initialize the barcode generator for GS1 DataMatrix with the specified payload
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.GS1DataMatrix, gs1CodeText))
        {
            // Configure the X dimension to 2 pixels (controls module size)
            generator.Parameters.Barcode.XDimension.Pixels = 2f;

            // Set the DataMatrix version to a 32x32 ECC200 matrix
            generator.Parameters.Barcode.DataMatrix.Version = DataMatrixVersion.ECC200_32x32;

            // Save the generated barcode as a PNG image to the defined path
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved
        Console.WriteLine($"GS1 DataMatrix barcode saved to: {outputPath}");
    }
}