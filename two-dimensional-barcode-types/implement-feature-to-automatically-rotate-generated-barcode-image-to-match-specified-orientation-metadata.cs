// Title: Automatic Rotation of Generated Barcode Image Based on Detected Orientation
// Description: Demonstrates generating a barcode, detecting its rotation angle, and re‑generating it with matching orientation.
// Category-Description: This example belongs to the Aspose.BarCode generation and recognition category. It showcases the use of BarcodeGenerator for creating barcodes, BarCodeReader for extracting metadata such as rotation angle, and how developers can adjust image orientation programmatically. Typical scenarios include preparing barcodes for printing on pre‑rotated media or aligning them with existing layout constraints.
// Prompt: Implement feature to automatically rotate generated barcode image to match specified orientation metadata.
// Tags: barcode symbology, generation, recognition, rotation, image, png, aspose.barcode

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Sample program that generates a barcode, reads its orientation metadata,
/// and re‑generates the barcode rotated to match the detected angle.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Executes the barcode generation,
    /// orientation detection, and rotated image creation steps.
    /// </summary>
    static void Main()
    {
        // --------------------------------------------------------------------
        // Create a unique temporary folder for the demo files.
        // --------------------------------------------------------------------
        string tempFolder = Path.Combine(Path.GetTempPath(), "BarcodeDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        // --------------------------------------------------------------------
        // Define file paths for the original and rotated barcode images.
        // --------------------------------------------------------------------
        string originalPath = Path.Combine(tempFolder, "original.png");
        string rotatedPath = Path.Combine(tempFolder, "rotated.png");

        // --------------------------------------------------------------------
        // Sample barcode text to encode.
        // --------------------------------------------------------------------
        string codeText = "ASPOSE123";

        // --------------------------------------------------------------------
        // Step 1: Generate a barcode with a known rotation (metadata source).
        // --------------------------------------------------------------------
        float sourceRotation = 45f;
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, codeText))
        {
            generator.Parameters.RotationAngle = sourceRotation;
            generator.Save(originalPath, BarCodeImageFormat.Png);
        }

        // Verify that the source image was created successfully.
        if (!File.Exists(originalPath))
        {
            Console.WriteLine("Failed to create source barcode image.");
            return;
        }

        // --------------------------------------------------------------------
        // Step 2: Read the orientation angle from the generated barcode.
        // --------------------------------------------------------------------
        double detectedAngle = 0.0;
        using (var reader = new BarCodeReader(originalPath, DecodeType.Code128))
        {
            foreach (BarCodeResult result in reader.ReadBarCodes())
            {
                detectedAngle = result.Region.Angle;
                Console.WriteLine($"Detected barcode angle: {detectedAngle} degrees");
                break; // Only need the first result.
            }
        }

        // --------------------------------------------------------------------
        // Step 3: Generate a new barcode rotated to match the detected angle.
        // --------------------------------------------------------------------
        float targetRotation = (float)detectedAngle;
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, codeText))
        {
            generator.Parameters.RotationAngle = targetRotation;
            generator.Save(rotatedPath, BarCodeImageFormat.Png);
        }

        // --------------------------------------------------------------------
        // Output the locations of the generated images.
        // --------------------------------------------------------------------
        Console.WriteLine($"Original barcode saved at: {originalPath}");
        Console.WriteLine($"Rotated barcode saved at: {rotatedPath}");
    }
}