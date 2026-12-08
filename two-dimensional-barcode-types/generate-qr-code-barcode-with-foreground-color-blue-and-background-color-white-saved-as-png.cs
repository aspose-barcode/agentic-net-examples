// Title: Generate QR Code with custom colors and save as PNG
// Description: Demonstrates creating a QR Code barcode with a blue foreground and white background, then saving it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating how to configure visual properties such as bar color and background color using the BarcodeGenerator class. Typical use cases include generating QR codes for marketing, product labeling, or data sharing where custom colors are required. Developers often need to set EncodeTypes, adjust colors, and export the barcode to common image formats like PNG.
// Prompt: Generate a QR Code barcode with foreground color blue and background color white, saved as PNG.
// Tags: qr code, barcode generation, color customization, png output, aspose.barcode, aspose.drawing

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Example program that generates a QR Code barcode with custom colors and saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Creates a QR Code with blue bars on a white background and writes it to disk.
    /// </summary>
    static void Main()
    {
        // Build the full path for the output PNG file in the current directory
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "qr_blue.png");

        try
        {
            // Initialize the barcode generator for QR encoding with the desired text
            using (var generator = new BarcodeGenerator(EncodeTypes.QR, "Hello World"))
            {
                // Set the foreground (bar) color to blue
                generator.Parameters.Barcode.BarColor = Aspose.Drawing.Color.Blue;

                // Set the background color to white
                generator.Parameters.BackColor = Aspose.Drawing.Color.White;

                // Save the generated barcode as a PNG image to the specified path
                generator.Save(outputPath, BarCodeImageFormat.Png);
            }

            // Inform the user where the QR Code image has been saved
            Console.WriteLine($"QR Code saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            // Output any errors that occur during barcode generation
            Console.WriteLine($"Error generating QR Code: {ex.Message}");
        }
    }
}