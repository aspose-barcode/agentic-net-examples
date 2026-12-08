// Title: Generate QR Code with specific aspect ratio and version
// Description: Creates a QR Code with aspect ratio 2.5 and version 8 from a payload and saves it as a PNG file.
// Category-Description: This example demonstrates Aspose.BarCode generation for QR symbology. It uses the BarcodeGenerator class together with EncodeTypes, QRVersion, and BarCodeImageFormat to configure QR code parameters such as version and aspect ratio. Typical use cases include creating QR codes for marketing, product labeling, or data sharing where precise size and version control are required. Developers working with barcode generation often need to adjust these settings to meet scanning requirements and visual design constraints.
// Prompt: Generate QR Code with aspect ratio 2.5, version 8, from the supplied payload and save as PNG.
// Tags: qr code, barcode generation, png, aspose.barcode, aspect ratio, version, c#

using System;
using System.IO;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates how to generate a QR code with a custom aspect ratio and version using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Generates a QR code from the provided payload (or a default value) and saves it as a PNG file.
    /// </summary>
    /// <param name="args">Command‑line arguments; the first argument is used as the QR code payload if supplied.</param>
    static void Main(string[] args)
    {
        // Determine the payload: use the first command‑line argument if present, otherwise fall back to a default string.
        string payload = args.Length > 0 ? args[0] : "SamplePayload";

        // Build the full path for the output PNG file in the current working directory.
        string outputPath = Path.Combine(Environment.CurrentDirectory, "qr_code.png");

        // Create a BarcodeGenerator for QR encoding with the specified payload.
        using (var generator = new BarcodeGenerator(EncodeTypes.QR, payload))
        {
            // Set the QR code version to 8 (Version08) to control the data capacity and size.
            generator.Parameters.Barcode.QR.Version = QRVersion.Version08;

            // Adjust the aspect ratio to 2.5 to influence the shape of the generated QR code.
            generator.Parameters.Barcode.QR.AspectRatio = 2.5f;

            // Save the generated QR code as a PNG image to the designated path.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the QR code image has been saved.
        Console.WriteLine($"QR code saved to: {outputPath}");
    }
}