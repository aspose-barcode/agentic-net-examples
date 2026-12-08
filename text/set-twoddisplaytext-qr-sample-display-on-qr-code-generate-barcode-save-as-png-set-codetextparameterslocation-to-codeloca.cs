// Title: Generate QR Code with Display Text Below and Save as PNG
// Description: Demonstrates how to set a custom display text for a QR code, position the text below the barcode, generate the QR image, and save it as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to customize QR code appearance using the BarcodeGenerator and its Parameters properties. It shows setting TwoDDisplayText and CodeTextParameters.Location to control human‑readable text placement, a common requirement when embedding QR codes in documents or UI. Developers often need to generate barcodes with tailored captions and export them to image formats such as PNG.
// Prompt: Set TwoDDisplayText "QR Sample Display" on a QR code, generate barcode, save as PNG. Set CodeTextParameters.Location to CodeLocation.Below.
// Tags: qr, barcode, display text, code location, png, aspose.barcode, generation

using System;
using System.IO;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that creates a QR code with custom display text placed below the barcode and saves it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates the QR code, configures display text and location, saves the image, and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Determine the full path for the output PNG file in the current directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "qr_sample.png");

        // Initialize the barcode generator for a QR code with the specified data.
        using (var generator = new BarcodeGenerator(EncodeTypes.QR, "1234567890"))
        {
            // Set the human‑readable text that will appear with the QR code.
            generator.Parameters.Barcode.CodeTextParameters.TwoDDisplayText = "QR Sample Display";

            // Position the display text below the QR code.
            generator.Parameters.Barcode.CodeTextParameters.Location = CodeLocation.Below;

            // Render the QR code and save it as a PNG image.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Output the location of the saved file.
        Console.WriteLine($"QR code saved to {outputPath}");
    }
}