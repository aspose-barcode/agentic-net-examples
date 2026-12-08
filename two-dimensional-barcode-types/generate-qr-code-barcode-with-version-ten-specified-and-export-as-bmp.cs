// Title: Generate QR Code with Version 10 and Save as BMP
// Description: This example creates a QR Code barcode using Aspose.BarCode, sets the QR version to 10, and saves the image as a BMP file.
// Category-Description: Demonstrates Aspose.BarCode barcode generation for QR Code symbology, focusing on version control and image export. It showcases the BarcodeGenerator class, QR version configuration via QRVersion, and saving the result with BarCodeImageFormat. Ideal for developers needing precise QR specifications and bitmap output in desktop or server applications.
// Prompt: Generate a QR Code barcode with version ten specified and export as BMP.
// Tags: qr code, barcode generation, bmp, aspose.barcode, version10, image export

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a QR Code with a specific version and saves it as a BMP image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define the output directory inside the system temporary folder.
        string outputDir = Path.Combine(Path.GetTempPath(), "AsposeBarCodeOutput");

        // Ensure the output directory exists.
        Directory.CreateDirectory(outputDir);

        // Build the full path for the BMP file to be created.
        string outputPath = Path.Combine(outputDir, "QrCodeVersion10.bmp");

        // Initialize the barcode generator for QR Code symbology with sample data.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.QR, "Sample QR Code"))
        {
            // Set the QR Code version to 10 (controls data capacity and matrix size).
            generator.Parameters.Barcode.QR.Version = QRVersion.Version10;

            // Define the size of each module (pixel dimension) for better readability.
            generator.Parameters.Barcode.XDimension.Pixels = 4f;

            // Save the generated barcode as a BMP image to the specified path.
            generator.Save(outputPath, BarCodeImageFormat.Bmp);
        }

        // Output the location of the saved QR Code image.
        Console.WriteLine($"QR Code saved to: {outputPath}");
    }
}