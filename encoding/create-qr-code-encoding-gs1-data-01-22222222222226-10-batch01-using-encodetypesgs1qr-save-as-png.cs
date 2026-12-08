// Title: Generate GS1 QR Code and Save as PNG
// Description: Demonstrates how to create a GS1 QR code containing product and batch information and save it as a PNG image using Aspose.BarCode.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating the use of BarcodeGenerator with EncodeTypes.GS1QR. It shows how to set barcode parameters such as X-dimension and export the result to common image formats. Developers working with GS1 data, QR codes, or needing to programmatically generate barcodes for labeling, inventory, or tracking can refer to this pattern.
// Prompt: Create a QR code encoding GS1 data "(01)22222222222226(10)BATCH01", using EncodeTypes.GS1QR, save as PNG.
// Tags: gs1qr,qr,barcode generation,png,aspose.barcode,barcodegenerator

using System;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Demonstrates generating a GS1 QR code and saving it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that creates the barcode, configures parameters, and writes the image to disk.
    /// </summary>
    /// <param name="args">Command-line arguments (not used).</param>
    static void Main(string[] args)
    {
        // Define the output file name
        string outputFile = "gs1qr.png";

        // GS1 data to encode: product identifier (01) and batch number (10)
        string gs1Data = "(01)22222222222226(10)BATCH01";

        // Initialize the barcode generator with GS1 QR symbology and the data
        using (var generator = new BarcodeGenerator(EncodeTypes.GS1QR, gs1Data))
        {
            // Optional: set the module (pixel) size for better readability
            generator.Parameters.Barcode.XDimension.Pixels = 8;

            // Save the generated barcode as a PNG image
            generator.Save(outputFile, BarCodeImageFormat.Png);
        }

        // Inform the user where the file was saved
        Console.WriteLine($"GS1 QR code saved to {outputFile}");
    }
}