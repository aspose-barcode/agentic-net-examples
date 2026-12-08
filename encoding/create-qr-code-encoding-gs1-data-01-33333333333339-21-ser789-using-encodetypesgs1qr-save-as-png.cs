// Title: Generate a GS1 QR Code and Save as PNG
// Description: Demonstrates how to create a GS1 QR code containing product and serial information using Aspose.BarCode, and save the result as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, showcasing the use of BarcodeGenerator with EncodeTypes.GS1QR. Developers commonly use these APIs to embed GS1 data in QR codes for inventory, tracking, and compliance purposes. Typical use cases include encoding GTINs and serial numbers for product identification in supply chain applications.
// Prompt: Create a QR code encoding GS1 data "(01)33333333333339(21)SER789", using EncodeTypes.GS1QR, save as PNG.
// Tags: qr, gs1qr, generation, png, aspose.barcode, barcodegenerator, encode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Example program that generates a GS1 QR code and saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Generates the barcode and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Define the full path for the output PNG file in the current working directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "gs1qr.png");

        try
        {
            // Initialize the barcode generator with GS1 QR encoding and the required GS1 data string.
            using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.GS1QR, "(01)33333333333339(21)SER789"))
            {
                // Set the X-dimension (module size) to 8 pixels for better readability.
                generator.Parameters.Barcode.XDimension.Pixels = 8;

                // Save the generated barcode image as a PNG file at the specified location.
                generator.Save(outputPath, BarCodeImageFormat.Png);
            }

            // Inform the user where the PNG file has been saved.
            Console.WriteLine($"GS1 QR code saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            // Output any errors that occur during barcode generation.
            Console.WriteLine($"Error generating barcode: {ex.Message}");
        }
    }
}