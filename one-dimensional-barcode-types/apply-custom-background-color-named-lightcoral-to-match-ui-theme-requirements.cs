// Title: Apply custom background color to a QR code barcode
// Description: Demonstrates how to set a specific background color (LightCoral) for a generated QR code using Aspose.BarCode.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to customize barcode appearance with the BarcodeGenerator class. Typical use cases include branding, UI theming, and visual integration of barcodes in applications. Developers often need to adjust colors, sizes, and formats to match design guidelines.
// Prompt: Apply a custom background color named “LightCoral” to match UI theme requirements.
// Tags: qr code, background color, barcode generation, png output, aspose.barcode, aspose.drawing

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Demonstrates applying a LightCoral background color to a QR code barcode and saving it as PNG.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates a QR code with a custom background color and writes the file path to the console.
    /// </summary>
    static void Main()
    {
        // Define the temporary output file path for the barcode image
        string outputPath = Path.Combine(Path.GetTempPath(), "barcode.png");

        // Initialize the barcode generator for QR code with the sample text "Sample"
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.QR, "Sample"))
        {
            // Apply the LightCoral background color to match UI theme requirements
            generator.Parameters.BackColor = Color.LightCoral;

            // Save the generated barcode as a PNG image to the specified path
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved
        Console.WriteLine($"Barcode image saved to: {outputPath}");
    }
}