// Title: QR Code with Display Text Below Saved as PNG
// Description: Demonstrates how to set a custom display text on a QR code, position the human‑readable text below the symbol, and save the result as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating the use of BarcodeGenerator with QR symbology. It showcases key API classes such as BarcodeGenerator, EncodeTypes, and CodeTextParameters to customize code text appearance. Typical use cases include adding descriptive labels to QR codes for marketing materials or product packaging, where developers need to control text placement and output format.
// Prompt: Set TwoDDisplayText to "QR Display Example" on a QR code, generate barcode, save as PNG. Set CodeTextParameters.Location to CodeLocation.Below.
// Tags: qr, display-text, png, barcodegenerator, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Generates a QR code with custom display text positioned below the symbol and saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates the QR code, configures display text, and writes the image to disk.
    /// </summary>
    /// <param name="args">Command‑line arguments (not used).</param>
    static void Main(string[] args)
    {
        // Define the output file path in the current working directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "qr_display.png");

        // Initialize the barcode generator for QR symbology with the encoded value "Sample".
        using (var generator = new BarcodeGenerator(EncodeTypes.QR, "Sample"))
        {
            // Set the human‑readable text that appears on the QR code.
            generator.Parameters.Barcode.CodeTextParameters.TwoDDisplayText = "QR Display Example";

            // Position the display text below the QR symbol.
            generator.Parameters.Barcode.CodeTextParameters.Location = CodeLocation.Below;

            // Save the generated QR code as a PNG image to the specified path.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the QR code image has been saved.
        Console.WriteLine($"QR code saved to {outputPath}");
    }
}