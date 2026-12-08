// Title: Read and Log Barcode Orientation from a Rotated Image
// Description: Demonstrates generating a Code128 barcode, rotating it to simulate a webcam frame, and using Aspose.BarCode to read the barcode and output its orientation angle.
// Category-Description: This example belongs to the Aspose.BarCode image processing and recognition category. It shows how to generate a barcode with BarcodeGenerator, manipulate the image (rotate/flip) using Aspose.Drawing, and then recognize the barcode with BarCodeReader to obtain orientation data. Developers working with barcode scanning from video streams or camera captures often need to handle rotated images and extract angle information, making this pattern useful for real‑time scanning applications.
// Prompt: Read barcodes from a video frame captured by a webcam and log orientation angles.
// Tags: code128, barcode-reading, image-rotation, aspose.barcode, barcodegenerator, barcodereader

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Sample program that generates a Code128 barcode, rotates it to mimic a captured video frame,
/// and reads the barcode while logging its orientation angle.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define the text to encode in the barcode.
        string codeText = "1234567890";

        // Create a barcode generator for Code128 symbology.
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, codeText))
        {
            // Generate the barcode image as a bitmap.
            using (Bitmap barcodeBitmap = generator.GenerateBarCodeImage())
            {
                // Rotate the bitmap 90 degrees to simulate a webcam frame with orientation.
                barcodeBitmap.RotateFlip(RotateFlipType.Rotate90FlipNone);

                // Save the rotated bitmap into a memory stream in PNG format.
                using (var ms = new MemoryStream())
                {
                    barcodeBitmap.Save(ms, ImageFormat.Png);
                    ms.Position = 0; // Reset stream position for reading.

                    // Initialize the barcode reader to decode all supported types from the stream.
                    using (var reader = new BarCodeReader(ms, DecodeType.AllSupportedTypes))
                    {
                        // Iterate through all detected barcodes.
                        foreach (BarCodeResult result in reader.ReadBarCodes())
                        {
                            // Output the decoded text.
                            Console.WriteLine($"CodeText: {result.CodeText}");
                            // Output the orientation angle of the barcode region.
                            Console.WriteLine($"Orientation Angle: {result.Region.Angle}");
                        }
                    }
                }
            }
        }
    }
}