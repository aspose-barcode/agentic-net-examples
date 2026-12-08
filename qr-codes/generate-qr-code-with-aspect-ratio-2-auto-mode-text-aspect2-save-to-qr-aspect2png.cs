// Title: Generate QR Code with Aspect Ratio 2 and Auto Mode
// Description: Demonstrates creating a QR Code with a custom aspect ratio of 2 using Aspose.BarCode, then saving it as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, showcasing how to use the BarcodeGenerator class together with EncodeTypes and BarCodeImageFormat to produce QR codes. Typical use cases include generating QR codes for URLs, product information, or authentication data where developers need control over visual properties such as aspect ratio. The snippet illustrates common steps—initializing the generator, configuring QR-specific parameters, and exporting the image—useful for developers building automated barcode creation pipelines.
// Prompt: Generate QR Code with aspect ratio 2, Auto mode, text "Aspect2", save to "qr_aspect2.png".
// Tags: qr code, generation, png, aspose.barcode, aspose.barcode.generation, aspose.drawing.imaging

using System;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing.Imaging;

/// <summary>
/// Example program that creates a QR code with a specific aspect ratio and saves it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Generates the QR code and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Define the output file name and format.
        const string outputPath = "qr_aspect2.png";

        // Initialize the barcode generator for QR encoding with the desired text.
        using (var generator = new BarcodeGenerator(EncodeTypes.QR, "Aspect2"))
        {
            // Set the QR code's aspect ratio to 2 (width to height).
            generator.Parameters.Barcode.QR.AspectRatio = 2;

            // Save the generated barcode image as a PNG file.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the QR code image has been saved.
        Console.WriteLine($"QR code saved to {outputPath}");
    }
}