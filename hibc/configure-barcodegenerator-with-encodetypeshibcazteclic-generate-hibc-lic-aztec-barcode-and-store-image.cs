// Title: Generate HIBC Aztec LIC Barcode and Save as PNG
// Description: Demonstrates configuring Aspose.BarCode's BarcodeGenerator to create a HIBC Aztec LIC barcode and store it as a PNG image file.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating how to use the BarcodeGenerator class with EncodeTypes.HIBCAztecLIC. It shows typical steps such as setting barcode parameters, adjusting module size, and saving the result in a common image format. Developers working with healthcare barcodes or needing to produce HIBC Aztec LIC symbols can reference this pattern for quick implementation.
// Prompt: Configure BarcodeGenerator with EncodeTypes.HIBCAztecLIC, generate the HIBC LIC Aztec barcode, and store the image.
// Tags: hibc, aztec, lic, barcode generation, png, aspose.barcode, encode types

using System;
using System.IO;
using Aspose.BarCode.Generation;
using Aspose.Drawing.Imaging;

/// <summary>
/// Demonstrates generating a HIBC Aztec LIC barcode and saving it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that creates the barcode, configures its size, and writes the image to disk.
    /// </summary>
    static void Main()
    {
        // Define the full path for the output PNG file in the system's temporary folder
        string outputPath = Path.Combine(Path.GetTempPath(), "HIBCAztecLIC.png");

        // Initialize the BarcodeGenerator with the HIBCAztecLIC symbology and sample data
        using (var generator = new BarcodeGenerator(EncodeTypes.HIBCAztecLIC, "A99912345"))
        {
            // Optional: set the module (pixel) size for better readability
            generator.Parameters.Barcode.XDimension.Pixels = 5f;

            // Save the generated barcode image to the specified path in PNG format
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved
        Console.WriteLine($"HIBC Aztec LIC barcode saved to: {outputPath}");
    }
}