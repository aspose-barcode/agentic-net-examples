// Title: Generate QR Code with 45‑Degree Rotation and Save as JPEG
// Description: Demonstrates how to create a QR code, rotate it 45 degrees, and save the image as a JPEG file using Aspose.BarCode.
// Category-Description: This example belongs to the Aspose.BarCode generation category, showcasing how to configure barcode appearance (rotation) and export formats. It uses the BarcodeGenerator class with EncodeTypes.QR, sets the RotationAngle property, and saves the result via BarCodeImageFormat. Developers often need to customize barcode orientation for branding or layout requirements and output images in common formats such as JPEG.
// Prompt: Apply a 45‑degree RotationAngle to a QR code and save the result as a JPEG image.
// Tags: qr code, rotation, jpeg, aspose.barcode, generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a QR code, applies a 45‑degree rotation, and saves it as a JPEG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define the output directory relative to the current working directory.
        string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "Output");

        // Ensure the output directory exists; create it if it does not.
        if (!Directory.Exists(outputDir))
        {
            Directory.CreateDirectory(outputDir);
        }

        // Build the full file path for the resulting JPEG image.
        string outputPath = Path.Combine(outputDir, "QrCode45Degree.jpg");

        // Initialize the barcode generator for a QR code with the desired text.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.QR, "Hello Aspose QR"))
        {
            // Rotate the generated QR code by 45 degrees.
            generator.Parameters.RotationAngle = 45f;

            // Save the rotated QR code as a JPEG image to the specified path.
            generator.Save(outputPath, BarCodeImageFormat.Jpeg);
        }

        // Inform the user where the QR code image has been saved.
        Console.WriteLine($"QR code saved to: {outputPath}");
    }
}