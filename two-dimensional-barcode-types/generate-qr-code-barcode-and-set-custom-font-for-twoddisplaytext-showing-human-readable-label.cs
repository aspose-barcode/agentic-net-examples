// Title: Generate QR Code with Custom Font for Human-Readable Text
// Description: Demonstrates how to create a QR Code barcode using Aspose.BarCode, customize the font of the human‑readable label, and save the result as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, focusing on two‑dimensional symbologies (QR Code) and text rendering customization. It showcases the BarcodeGenerator class, EncodeTypes enumeration, and CodeTextParameters for setting font mode, font family, style, size, and TwoDDisplayText. Developers often need to generate QR codes with readable captions in reports, packaging, or UI elements, and this snippet provides a concise pattern for achieving that.
// Prompt: Generate QR Code barcode and set custom font for TwoDDisplayText showing human readable label.
// Tags: qr code, two-dimensional barcode, custom font, human readable text, aspose.barcode, barcode generation, png output

using System;
using System.Text;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Example program that generates a QR Code with a custom font for the human‑readable label.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Creates a QR Code, applies custom font settings to the display text,
    /// and saves the image as a PNG file.
    /// </summary>
    static void Main()
    {
        // Define the output file path for the generated barcode image.
        string outputPath = "qr_custom_font.png";

        // Initialize the QR code generator with the desired data to encode.
        using (var generator = new BarcodeGenerator(EncodeTypes.QR, "https://example.com"))
        {
            // Optional: Adjust the size of a single QR module (X dimension) in points.
            generator.Parameters.Barcode.XDimension.Point = 2f;

            // Switch to manual font mode so we can specify custom font attributes.
            generator.Parameters.Barcode.CodeTextParameters.FontMode = FontMode.Manual;

            // Configure the custom font: Helvetica, bold, 14‑point size.
            generator.Parameters.Barcode.CodeTextParameters.Font.FamilyName = "Helvetica";
            generator.Parameters.Barcode.CodeTextParameters.Font.Style = FontStyle.Bold;
            generator.Parameters.Barcode.CodeTextParameters.Font.Size.Point = 14f;

            // Set the human‑readable text that will appear below the QR code.
            generator.Parameters.Barcode.CodeTextParameters.TwoDDisplayText = "Sample QR Code";

            // Render and save the barcode image in PNG format.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"QR code generated and saved to: {outputPath}");
    }
}