// Title: Generate QR Code with custom green foreground and black background
// Description: Demonstrates creating a QR Code barcode, setting a green foreground color and a black background, and saving it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating how to customize barcode appearance using the BarcodeGenerator class. Typical use cases include branding QR codes with corporate colors or improving visual contrast. Developers often need to adjust BarColor and BackColor properties to match design requirements.
// Prompt: Generate QR Code barcode and apply custom color palette with green foreground and black background.
// Tags: qr code, barcode generation, color customization, png output, aspose.barcode, aspose.drawing

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Demonstrates generating a QR Code barcode with a green foreground and black background using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates the QR Code and saves it to a PNG file.
    /// </summary>
    static void Main()
    {
        // Build the full path for the output PNG file in the current working directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "qr_green_on_black.png");

        try
        {
            // Initialize the barcode generator for QR Code symbology with the desired text.
            using (var generator = new BarcodeGenerator(EncodeTypes.QR, "Hello World"))
            {
                // Set the foreground (barcode) color to green.
                generator.Parameters.Barcode.BarColor = Color.Green;

                // Set the background color to black.
                generator.Parameters.BackColor = Color.Black;

                // Save the generated barcode as a PNG image to the specified path.
                generator.Save(outputPath, BarCodeImageFormat.Png);
            }

            // Inform the user where the QR Code image has been saved.
            Console.WriteLine($"QR Code saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            // Output any errors that occur during barcode generation.
            Console.WriteLine($"Error generating QR Code: {ex.Message}");
        }
    }
}