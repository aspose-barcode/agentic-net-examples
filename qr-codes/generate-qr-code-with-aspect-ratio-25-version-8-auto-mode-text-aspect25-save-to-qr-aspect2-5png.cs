// Title: Generate QR Code with custom aspect ratio, version, and auto encode mode
// Description: Demonstrates how to create a QR code with an aspect ratio of 2.5, set the QR version to 8, use Auto encode mode, and save the result as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, showcasing the use of BarcodeGenerator, EncodeTypes, and QR-specific parameters (AspectRatio, Version, EncodeMode). Typical scenarios include creating QR codes for marketing, inventory tracking, or authentication where precise visual dimensions and version control are required. Developers often need to adjust QR settings to meet design guidelines or data capacity constraints, making this pattern a common reference for QR code customization in .NET applications.
// Prompt: Generate QR Code with aspect ratio 2.5, version 8, Auto mode, text "Aspect2.5", save to "qr_aspect2_5.png".
// Tags: qr code, aspect ratio, version, auto mode, png, aspose.barcode, generation

using System;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a QR code with specific visual and encoding settings
/// using the Aspose.BarCode library.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Creates a QR code with an aspect ratio of 2.5,
    /// QR version 8, Auto encode mode, and saves it as a PNG file.
    /// </summary>
    /// <param name="args">Command‑line arguments (not used).</param>
    static void Main(string[] args)
    {
        // Define the output file name.
        const string outputPath = "qr_aspect2_5.png";

        // Initialize the barcode generator for QR code with the desired text.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.QR, "Aspect2.5"))
        {
            // Set the QR code's aspect ratio to 2.5 (width/height).
            generator.Parameters.Barcode.QR.AspectRatio = 2.5f;

            // Specify QR version 8, which determines the matrix size and data capacity.
            generator.Parameters.Barcode.QR.Version = QRVersion.Version08;

            // Use automatic encoding mode to let the library choose the optimal mode.
            generator.Parameters.Barcode.QR.EncodeMode = QREncodeMode.Auto;

            // Save the generated QR code as a PNG image to the specified path.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user that the QR code has been saved.
        Console.WriteLine($"QR code saved to {outputPath}");
    }
}