// Title: Generate QR Code with Extended Mode and FNC Symbols
// Description: Demonstrates creating a QR code using the Extended encoding mode that supports FNC symbols, then saving it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to use BarcodeGenerator with EncodeTypes.QR, configure QREncodeMode, and produce image files. Developers commonly use these APIs to create QR codes for product tracking, marketing, or data exchange, needing control over encoding modes and output formats.
// Prompt: Generate QR Code using Extended mode with FNC symbols and plain text "FNCtest", save to "qr_extended_fnc.png".
// Tags: qr code, extended mode, fnc symbols, png, aspose.barcode, barcode generation

using System;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing.Imaging;

/// <summary>
/// Demonstrates generating a QR code with Extended mode and FNC symbols using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates the QR code and saves it to a PNG file.
    /// </summary>
    static void Main()
    {
        // Define the output file name.
        const string outputPath = "qr_extended_fnc.png";

        // Initialize the barcode generator for QR code symbology.
        using (var generator = new BarcodeGenerator(EncodeTypes.QR))
        {
            // Set the plain text to encode, which includes FNC symbols.
            generator.CodeText = "FNCtest";

            // Configure the QR code to use Extended encoding mode.
            generator.Parameters.Barcode.QR.EncodeMode = QREncodeMode.Extended;

            // Save the generated QR code as a PNG image.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the file was saved.
        Console.WriteLine($"QR code saved to {outputPath}");
    }
}