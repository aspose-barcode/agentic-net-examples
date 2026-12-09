// Title: Generate Postnet barcode with custom XDimension and save as JPEG
// Description: This example creates a Postnet barcode with a 2‑pixel X‑dimension and saves it as a JPEG image.
// Category-Description: Demonstrates Aspose.BarCode barcode generation for the Postnet symbology. It shows how to configure barcode parameters such as XDimension using the BarcodeGenerator class, and how to export the result to a JPEG file. Useful for developers needing to produce postal barcodes for mailing applications, label printing, or integration with logistics systems.
// Prompt: Generate a Postnet barcode with XDimension 2 pixels and save as JPEG.
// Tags: postnet, barcode, generation, xdimension, jpeg, aspose.barcode, imageformat

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a Postnet barcode with a specific XDimension
/// and saves it as a JPEG image using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define a temporary output directory for the generated barcode image.
        string outputDir = Path.Combine(Path.GetTempPath(), "AsposeBarcodeDemo");

        // Ensure the output directory exists.
        Directory.CreateDirectory(outputDir);

        // Build the full file path for the JPEG image.
        string outputPath = Path.Combine(outputDir, "PostnetBarcode.jpg");

        // Initialize the barcode generator with Postnet symbology and the data to encode.
        using (var generator = new BarcodeGenerator(EncodeTypes.Postnet, "123456"))
        {
            // Set the XDimension (module width) to 2 pixels.
            generator.Parameters.Barcode.XDimension.Pixels = 2f;

            // Save the generated barcode as a JPEG file.
            generator.Save(outputPath, BarCodeImageFormat.Jpeg);
        }

        // Output the location of the saved barcode image.
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}