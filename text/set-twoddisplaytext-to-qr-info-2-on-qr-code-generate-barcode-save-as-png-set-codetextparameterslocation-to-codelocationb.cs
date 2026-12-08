// Title: Generate QR code with custom display text and code text location
// Description: Demonstrates setting TwoDDisplayText on a QR code, positioning the code text below the barcode, and saving the result as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to customize QR code appearance using the BarcodeGenerator class. It shows how to modify CodeTextParameters such as TwoDDisplayText and Location, which are common tasks when developers need to add human‑readable information to barcodes and control its placement. Suitable for searches about QR code generation, display text, and code text positioning with Aspose.BarCode.
// Prompt: Set TwoDDisplayText to "QR Info 2" on a QR code, generate barcode, save as PNG. Set CodeTextParameters.Location to CodeLocation.Below.
// Tags: qr code, display text, codetext location, png output, aspose.barcode, barcode generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a QR code with custom display text and positioning the code text below the barcode.
/// </summary>
class Program
{
    /// <summary>
    /// Creates a QR code, sets display text and code text location, saves as PNG, and writes the output path to console.
    /// </summary>
    static void Main()
    {
        // Define the full path where the PNG image will be saved.
        string outputPath = Path.Combine(Environment.CurrentDirectory, "qr.png");

        // Initialize the barcode generator for a QR code with the data "123456".
        using (var generator = new BarcodeGenerator(EncodeTypes.QR, "123456"))
        {
            // Set the human‑readable text that appears on the QR code.
            generator.Parameters.Barcode.CodeTextParameters.TwoDDisplayText = "QR Info 2";

            // Position the code text below the QR symbol.
            generator.Parameters.Barcode.CodeTextParameters.Location = CodeLocation.Below;

            // Save the generated barcode as a PNG file.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the QR code image was saved.
        Console.WriteLine($"QR code saved to {outputPath}");
    }
}