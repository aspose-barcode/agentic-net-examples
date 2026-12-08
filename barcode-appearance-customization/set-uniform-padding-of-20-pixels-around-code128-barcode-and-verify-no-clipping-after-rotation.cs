// Title: Code128 Barcode with Uniform Padding and Rotation Verification
// Description: Demonstrates how to generate a Code128 barcode with a 20‑pixel uniform padding, rotate it, and verify that the barcode remains readable after rotation.
// Category-Description: This example belongs to the Aspose.BarCode generation and recognition category. It shows how to use BarcodeGenerator to set padding, apply rotation, and BarCodeReader to decode the image. Developers working with barcode imaging often need to adjust quiet zones and ensure that transformations such as rotation do not cause clipping, making this pattern useful for preparing barcodes for print or display.
// Prompt: Set uniform Padding of 20 pixels around a Code128 barcode and verify no clipping after rotation.
// Tags: code128, padding, rotation, barcode generation, barcode recognition, png, aspose.barcode, aspose.drawing

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;

/// <summary>
/// Generates a Code128 barcode with uniform padding, rotates it, and verifies readability after rotation.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates a barcode image, rotates it, and checks if it can be decoded.
    /// </summary>
    static void Main()
    {
        // Define the barcode text and output file path.
        string codeText = "ASPOSE123";
        string imagePath = Path.Combine(Path.GetTempPath(), "code128_padding.png");

        // Generate a Code128 barcode with 20‑pixel padding on all sides and rotate it 90 degrees.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Code128, codeText))
        {
            // Set uniform padding (quiet zone) in pixels.
            generator.Parameters.Barcode.Padding.Left.Pixels = 20f;
            generator.Parameters.Barcode.Padding.Top.Pixels = 20f;
            generator.Parameters.Barcode.Padding.Right.Pixels = 20f;
            generator.Parameters.Barcode.Padding.Bottom.Pixels = 20f;

            // Apply a 90‑degree rotation to the barcode image.
            generator.Parameters.RotationAngle = 90f;

            // Save the rotated barcode as a PNG file.
            generator.Save(imagePath, BarCodeImageFormat.Png);
        }

        // Verify that the rotated barcode can be read (i.e., no clipping occurred).
        bool isReadable = false;
        using (BarCodeReader reader = new BarCodeReader(imagePath, DecodeType.Code128))
        {
            foreach (BarCodeResult result in reader.ReadBarCodes())
            {
                if (result != null && result.CodeText == codeText)
                {
                    isReadable = true;
                    break;
                }
            }
        }

        // Output the verification result.
        Console.WriteLine(isReadable
            ? "Barcode read successfully after rotation – no clipping detected."
            : "Failed to read barcode after rotation – possible clipping.");
    }
}