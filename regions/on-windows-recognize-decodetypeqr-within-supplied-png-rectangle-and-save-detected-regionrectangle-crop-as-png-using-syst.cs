// Title: Detect QR Code in PNG and Save Cropped Region as PNG
// Description: The example loads a PNG image, searches a defined rectangle for a QR code, and saves the QR code's bounding box as a new PNG file.
// Category-Description: This sample belongs to the Aspose.BarCode recognition category, illustrating how to use BarCodeReader with DecodeType.QR to locate barcodes within a specific image region. It demonstrates extracting the Region.Rectangle of a detected barcode and cropping the source bitmap using Aspose.Drawing classes. Developers working with barcode scanning, image preprocessing, or custom cropping workflows will find this pattern useful.
// Prompt: On Windows, recognize DecodeType.QR within a supplied PNG rectangle and save the detected Region.Rectangle crop as PNG using System.Drawing.
// Tags: qr, barcode, recognition, cropping, png, aspose.barcode, asposedrawing, system.drawing

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Demonstrates QR code detection within a specified region of a PNG image and saves the detected area as a cropped PNG.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Loads the source image, defines a search region, detects a QR code, and writes the cropped region to a file.
    /// </summary>
    static void Main()
    {
        // Paths for input and output images
        string inputPath = "sample.png";
        string outputPath = "qr_crop.png";

        // Verify that the input file exists before proceeding
        if (!File.Exists(inputPath))
        {
            Console.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Define the region of the image to search for a QR code (example values)
        var searchRegion = new Rectangle(0, 0, 800, 800);

        // Load the source bitmap and create a BarCodeReader limited to the search region and QR decoding
        using (Bitmap sourceBitmap = new Bitmap(inputPath))
        using (BarCodeReader reader = new BarCodeReader(sourceBitmap, searchRegion, DecodeType.QR))
        {
            bool found = false;

            // Iterate through all detected barcodes (stop after the first QR code)
            foreach (BarCodeResult result in reader.ReadBarCodes())
            {
                // Retrieve the bounding rectangle of the detected QR code
                var rectF = result.Region.Rectangle;
                var cropRect = new Rectangle(
                    (int)rectF.X,
                    (int)rectF.Y,
                    (int)rectF.Width,
                    (int)rectF.Height);

                // Crop the source bitmap to the QR code region and save as PNG
                using (Bitmap cropped = sourceBitmap.Clone(cropRect, sourceBitmap.PixelFormat))
                {
                    cropped.Save(outputPath, ImageFormat.Png);
                    Console.WriteLine($"QR code detected. Cropped image saved to: {outputPath}");
                }

                found = true;
                break; // Process only the first detected QR code
            }

            // Inform the user if no QR code was found in the specified region
            if (!found)
            {
                Console.WriteLine("No QR code detected in the specified region.");
            }
        }
    }
}