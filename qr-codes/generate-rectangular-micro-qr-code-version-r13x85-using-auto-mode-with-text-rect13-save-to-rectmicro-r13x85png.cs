// Title: Generate a Rectangular Micro QR Code (R13x85) and save as PNG
// Description: Demonstrates creating a rectangular Micro QR Code with Aspose.BarCode, using auto mode and saving the image as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating how to configure QR code parameters (specifically RectMicroQR versions) with the BarcodeGenerator class. Typical use cases include generating compact QR codes for product labeling or mobile scanning, where developers need to select appropriate QR versions and export the result to common image formats.
// Prompt: Generate Rectangular Micro QR Code version R13x85 using Auto mode with text "Rect13", save to "rectmicro_r13x85.png".
// Tags: rectmicroqr, generation, png, barcodegenerator, parameters

using System;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Example program that generates a rectangular Micro QR Code and saves it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Creates the barcode, configures version, saves to file, and writes a confirmation message.
    /// </summary>
    static void Main()
    {
        // Define the output file path for the generated barcode image.
        string outputPath = "rectmicro_r13x85.png";

        // Initialize the BarcodeGenerator with the RectMicroQR symbology and the desired text.
        using (var generator = new BarcodeGenerator(EncodeTypes.RectMicroQR, "Rect13"))
        {
            // Set the RectMicroQR version. R13x85 is not available, so the nearest version R13x77 is used.
            generator.Parameters.Barcode.QR.RectMicroQrVersion = RectMicroQRVersion.R13x77;

            // Save the generated barcode image to the specified path in PNG format.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Output a confirmation message indicating where the file was saved.
        Console.WriteLine($"Rectangular Micro QR Code saved to {outputPath}");
    }
}