// Title: Generate GS1 DataMatrix barcode with multiple Application Identifiers and save as JPEG
// Description: Demonstrates creating a GS1 DataMatrix barcode that contains several Application Identifiers and exporting the image to JPEG format.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to use the BarcodeGenerator class with EncodeTypes.GS1DataMatrix. It shows typical steps such as preparing output directories, configuring barcode parameters (e.g., XDimension), and saving the result in a common image format. Developers working on product labeling, inventory tracking, or any GS1‑compliant encoding scenarios can use this pattern as a reference.
// Prompt: Create a GS1 DataMatrix barcode using multiple Application Identifiers and export to a JPEG format.
// Tags: gs1, datamatrix, barcode, generation, jpeg, aspose.barcode, encode types, application identifiers

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a GS1 DataMatrix barcode containing multiple Application Identifiers
/// and saves the barcode image as a JPEG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates the barcode, configures its appearance, and writes the image to disk.
    /// </summary>
    static void Main()
    {
        // Define a temporary output directory and ensure it exists
        string outputDir = Path.Combine(Path.GetTempPath(), "AsposeBarcodeDemo");
        if (!Directory.Exists(outputDir))
        {
            Directory.CreateDirectory(outputDir);
        }

        // Full path for the resulting JPEG file
        string outputPath = Path.Combine(outputDir, "GS1DataMatrix.jpg");

        // GS1 DataMatrix payload with multiple Application Identifiers:
        // (01) – GTIN, (21) – Serial Number, (30) – Quantity
        string codeText = "(01)12345678901231(21)ASPOSE(30)9876";

        // Initialize the barcode generator with the GS1 DataMatrix symbology and the payload
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.GS1DataMatrix, codeText))
        {
            // Optional: increase the module (pixel) size for better readability
            generator.Parameters.Barcode.XDimension.Pixels = 4f;

            // Save the generated barcode as a JPEG image
            generator.Save(outputPath, BarCodeImageFormat.Jpeg);
        }

        // Inform the user where the barcode image was saved
        Console.WriteLine($"GS1 DataMatrix barcode saved to: {outputPath}");
    }
}