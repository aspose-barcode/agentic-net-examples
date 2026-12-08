// Title: Generate QR Code with automatic version selection and save as JPEG
// Description: Demonstrates creating a QR Code barcode using Aspose.BarCode, letting the library choose the optimal QR version, and exporting the image as a JPEG file.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, showcasing the BarcodeGenerator class for QR Code symbology. It illustrates typical use cases such as encoding text into a QR Code, configuring visual parameters, and saving the result in common image formats. Developers working with barcode creation often need to generate QR codes dynamically and export them for web or print usage.
// Prompt: Generate a QR Code barcode with automatic version selection and export as JPEG.
// Tags: qr code, barcode generation, jpeg output, aspose.barcode, encode types, barcodegenerator

using System;
using System.IO;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a QR Code barcode and saving it as a JPEG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that creates the QR Code and writes the output file path to the console.
    /// </summary>
    static void Main()
    {
        // Determine the full path for the output JPEG file in the current directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "qr_code.jpg");

        // Initialize the barcode generator with QR symbology and the text to encode.
        using (var generator = new BarcodeGenerator(EncodeTypes.QR, "Hello Aspose QR"))
        {
            // Set the size of each QR module (pixel dimension) for better readability.
            generator.Parameters.Barcode.XDimension.Pixels = 4f;

            // Save the generated QR Code as a JPEG image to the specified path.
            generator.Save(outputPath, BarCodeImageFormat.Jpeg);
        }

        // Output the location of the saved QR Code image.
        Console.WriteLine($"QR Code saved to: {outputPath}");
    }
}