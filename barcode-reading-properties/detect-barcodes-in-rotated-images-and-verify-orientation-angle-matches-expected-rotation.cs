// Title: Detect rotated barcode and verify orientation angle
// Description: Demonstrates generating a Code128 barcode rotated by a specific angle, saving it as an image, and using Aspose.BarCode to detect the barcode and confirm the detected orientation matches the expected rotation.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation and recognition category. It shows how to use BarcodeGenerator to create a rotated barcode image and BarCodeReader to read the barcode and retrieve its region angle. Developers working with image preprocessing, barcode scanning in rotated documents, or orientation correction can use these APIs to validate and adjust barcode orientation.
// Prompt: Detect barcodes in rotated images and verify orientation angle matches expected rotation.
// Tags: barcode, rotation, orientation, code128, generation, recognition, aspose.barcode, image, angle

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;

/// <summary>
/// Example program that generates a rotated barcode, reads it back, and verifies the detected orientation angle.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates a rotated Code128 barcode, reads it, and checks the orientation.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary folder for the generated image
        string tempFolder = Path.Combine(Path.GetTempPath(), "BarcodeRotated_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);
        string imagePath = Path.Combine(tempFolder, "rotated.png");

        // Define the expected rotation angle for the barcode
        float expectedAngle = 90f;

        // Generate a Code128 barcode rotated by the expected angle and save it as PNG
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "ASPOSE"))
        {
            generator.Parameters.RotationAngle = expectedAngle;
            generator.Save(imagePath, BarCodeImageFormat.Png);
        }

        // Verify that the image file was created successfully
        if (!File.Exists(imagePath))
        {
            Console.WriteLine("Failed to create barcode image.");
            Cleanup(tempFolder);
            return;
        }

        // Read the barcode from the image and obtain the detected orientation angle
        using (var reader = new BarCodeReader(imagePath, DecodeType.Code128))
        {
            bool found = false;
            foreach (BarCodeResult result in reader.ReadBarCodes())
            {
                double detectedAngle = result.Region.Angle;
                Console.WriteLine($"Detected CodeType: {result.CodeTypeName}");
                Console.WriteLine($"Detected CodeText: {result.CodeText}");
                Console.WriteLine($"Detected Angle: {detectedAngle}");

                // Compare the detected angle with the expected angle (tolerance 0.1 degree)
                if (Math.Abs(detectedAngle - expectedAngle) < 0.1)
                {
                    Console.WriteLine("Orientation matches expected rotation.");
                }
                else
                {
                    Console.WriteLine($"Orientation mismatch. Expected {expectedAngle}, got {detectedAngle}");
                }

                found = true;
            }

            if (!found)
            {
                Console.WriteLine("No barcode detected in the image.");
            }
        }

        // Clean up temporary files and folder
        Cleanup(tempFolder);
    }

    /// <summary>
    /// Deletes the specified folder and all its contents. Logs any errors that occur during cleanup.
    /// </summary>
    /// <param name="folderPath">The path of the folder to delete.</param>
    static void Cleanup(string folderPath)
    {
        try
        {
            if (Directory.Exists(folderPath))
            {
                Directory.Delete(folderPath, true);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Cleanup failed: {ex.Message}");
        }
    }
}