// Title: Recognize DataMatrix barcode in a PNG region and save cropped image
// Description: Demonstrates how to detect a DataMatrix barcode within a specified rectangle of a PNG file on Windows and save the barcode region as a separate PNG using System.Drawing.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition category. It shows how to use BarCodeReader with a defined search region and DecodeType.DataMatrix, retrieve the barcode’s Region.Rectangle, and crop the original image using Aspose.Drawing. Typical use cases include extracting barcodes from scanned documents or images where only a portion of the image needs to be processed. Developers often need to limit the scanning area for performance and then save the detected barcode image for further processing.
// Prompt: On Windows, recognize DecodeType.DataMatrix within a supplied PNG rectangle and save the detected Region.Rectangle crop as PNG using System.Drawing.
// Tags: datamatrix, barcode recognition, image cropping, png, aspose.barcode, aspose.drawing, windows

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Example program that detects a DataMatrix barcode within a defined rectangle of a PNG image
/// and saves the detected barcode region as a separate PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define input and output file paths
        string inputPath = "sample.png";
        string outputPath = "cropped.png";

        // Define the rectangle (x, y, width, height) that limits the search area
        int rectX = 0;
        int rectY = 0;
        int rectWidth = 200;
        int rectHeight = 200;

        // Verify that the input file exists before proceeding
        if (!File.Exists(inputPath))
        {
            Console.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the source image into a Bitmap object
        using (Bitmap bitmap = new Bitmap(inputPath))
        {
            // Create a Rectangle that represents the search region
            Rectangle searchRegion = new Rectangle(rectX, rectY, rectWidth, rectHeight);

            // Specify the barcode type to look for
            BaseDecodeType decodeType = DecodeType.DataMatrix;

            // Initialize the BarCodeReader with the bitmap, search region, and decode type
            using (BarCodeReader reader = new BarCodeReader(bitmap, searchRegion, decodeType))
            {
                // Perform barcode detection
                BarCodeResult[] results = reader.ReadBarCodes();

                // If no barcodes are found, inform the user and exit
                if (results.Length == 0)
                {
                    Console.WriteLine("No DataMatrix barcode detected in the specified region.");
                    return;
                }

                // Use the first detected barcode result
                BarCodeResult result = results[0];

                // Retrieve the rectangle that bounds the detected barcode
                var barcodeRect = result.Region.Rectangle;

                // Crop the original bitmap to the barcode rectangle
                using (Bitmap cropped = bitmap.Clone(barcodeRect, bitmap.PixelFormat))
                {
                    // Save the cropped barcode image as PNG
                    using (FileStream fs = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
                    {
                        cropped.Save(fs, ImageFormat.Png);
                    }
                }

                // Output detection details
                Console.WriteLine($"Detected barcode text: {result.CodeText}");
                Console.WriteLine($"Cropped barcode image saved to: {outputPath}");
            }
        }
    }
}