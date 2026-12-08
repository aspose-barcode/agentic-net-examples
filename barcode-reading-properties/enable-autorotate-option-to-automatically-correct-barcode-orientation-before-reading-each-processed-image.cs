// Title: Auto‑rotate QR barcode detection example
// Description: Demonstrates generating a QR barcode rotated by 90° and using Aspose.BarCode's auto‑rotate feature to correctly read it.
// Category-Description: This example belongs to the Aspose.BarCode generation and recognition category. It showcases the BarcodeGenerator class for creating barcodes and the BarCodeReader class for decoding them. Developers often need to handle barcodes that are scanned at arbitrary orientations; enabling auto‑rotate allows the reader to automatically correct orientation before decoding, simplifying image‑processing pipelines.
// Prompt: Enable autoRotate option to automatically correct barcode orientation before reading each processed image.
// Tags: qr, barcode, autorotate, generation, recognition, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Provides a demo that generates a rotated QR code and reads it using the auto‑rotate feature.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the demo. Generates a rotated QR barcode, reads it with automatic orientation correction,
    /// and cleans up temporary files.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary folder for the demo files.
        string tempDir = Path.Combine(Path.GetTempPath(), "AutoRotateDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempDir);

        // Path for the generated rotated QR barcode image.
        string barcodePath = Path.Combine(tempDir, "rotated_qr.png");

        // Generate a QR barcode and rotate it by 90 degrees.
        using (var generator = new BarcodeGenerator(EncodeTypes.QR, "HelloWorld"))
        {
            generator.Parameters.RotationAngle = 90;
            generator.Save(barcodePath, BarCodeImageFormat.Png);
        }

        // Verify that the barcode image was successfully created.
        if (!File.Exists(barcodePath))
        {
            Console.WriteLine("Barcode image was not created.");
            Cleanup(tempDir);
            return;
        }

        // Read the rotated barcode; the reader automatically corrects orientation.
        using (var reader = new BarCodeReader(barcodePath, DecodeType.QR))
        {
            foreach (BarCodeResult result in reader.ReadBarCodes())
            {
                Console.WriteLine($"Code Type : {result.CodeTypeName}");
                Console.WriteLine($"Code Text : {result.CodeText}");
                Console.WriteLine($"Detected Orientation Angle : {result.Region.Angle} degrees");
            }
        }

        // Remove temporary files and folder.
        Cleanup(tempDir);
    }

    /// <summary>
    /// Deletes the specified directory and its contents. Errors are ignored to avoid affecting program exit.
    /// </summary>
    /// <param name="directory">The path of the directory to delete.</param>
    static void Cleanup(string directory)
    {
        try
        {
            if (Directory.Exists(directory))
            {
                Directory.Delete(directory, true);
            }
        }
        catch
        {
            // Ignored - cleanup failure should not affect program exit
        }
    }
}