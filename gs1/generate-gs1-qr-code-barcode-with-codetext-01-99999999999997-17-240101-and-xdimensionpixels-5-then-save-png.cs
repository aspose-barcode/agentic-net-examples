// Title: Generate GS1 QR Code and Save as PNG
// Description: Demonstrates creating a GS1 QR Code barcode with a specific GS1 Application Identifier string, setting the module size, and saving the result as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating how to use the BarcodeGenerator class with EncodeTypes.GS1QR, configure barcode parameters such as XDimension, and export the barcode to common image formats. Developers working with GS1 data carriers, QR codes, or needing to produce printable barcode images will find this pattern useful.
// Prompt: Generate a GS1 QR Code barcode with CodeText "(01)99999999999997(17)240101" and XDimension.Pixels 5, then save PNG.
// Tags: gs1qr, barcode, generation, png, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a GS1 QR Code barcode and saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Creates the barcode, configures its size, and writes the image to disk.
    /// </summary>
    static void Main()
    {
        // Build the full path for the output PNG file in the current directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "gs1qr.png");

        try
        {
            // Initialize the barcode generator with GS1 QR encoding and the required GS1 data string.
            using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.GS1QR, "(01)99999999999997(17)240101"))
            {
                // Set the module (X) dimension to 5 pixels to control barcode size.
                generator.Parameters.Barcode.XDimension.Pixels = 5;

                // Save the generated barcode as a PNG image to the specified path.
                generator.Save(outputPath, BarCodeImageFormat.Png);
            }

            // Inform the user that the barcode was successfully saved.
            Console.WriteLine($"GS1 QR Code saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            // Output any errors that occurred during barcode generation.
            Console.WriteLine($"Error generating barcode: {ex.Message}");
        }
    }
}