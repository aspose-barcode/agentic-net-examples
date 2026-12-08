// Title: Capture barcode region and convert to pixel coordinates
// Description: Demonstrates generating a barcode, reading its region rectangle, and converting the region from point units to absolute pixel values using image resolution.
// Category-Description: This example belongs to the Aspose.BarCode generation and recognition category. It showcases the use of BarcodeGenerator for creating barcodes, BarCodeReader for detecting them, and the Region property to obtain bounding rectangles. Developers often need to map barcode locations to pixel coordinates for overlay, cropping, or UI interactions, making this pattern a common requirement in imaging and document processing solutions.
// Prompt: Capture barcode region as a rectangle object and convert coordinates to absolute pixel values.
// Tags: barcode, region, rectangle, pixel conversion, code128, generation, recognition, aspose.barcode, csharp

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Example program that generates a barcode, reads it, and converts the detected region
/// from point units to absolute pixel coordinates.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates a barcode image, reads the barcode,
    /// extracts its region rectangle, converts the rectangle to pixel values,
    /// and outputs the information to the console.
    /// </summary>
    static void Main()
    {
        // Prepare a temporary folder and file path for the generated barcode image
        string tempFolder = Path.Combine(Path.GetTempPath(), "BarcodeRegionDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);
        string barcodePath = Path.Combine(tempFolder, "sample.png");

        // Generate a sample Code128 barcode image
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "1234567890"))
        {
            // Set a high resolution (e.g., 300 DPI) to illustrate coordinate conversion
            generator.Parameters.Resolution = 300;
            generator.Save(barcodePath, BarCodeImageFormat.Png);
        }

        // Verify that the barcode image was created successfully
        if (!File.Exists(barcodePath))
        {
            Console.WriteLine("Failed to create barcode image.");
            return;
        }

        // Load the image as a bitmap to obtain its DPI (dots per inch)
        using (Bitmap bitmap = new Bitmap(barcodePath))
        {
            float dpiX = bitmap.HorizontalResolution; // Assume square pixels (dpiX == dpiY)

            // Initialize the barcode reader for all supported symbologies
            using (var reader = new BarCodeReader(barcodePath, DecodeType.AllSupportedTypes))
            {
                // Iterate through all detected barcodes in the image
                foreach (BarCodeResult result in reader.ReadBarCodes())
                {
                    // Obtain the rectangle that bounds the detected barcode (in points)
                    var rect = result.Region.Rectangle;

                    // Convert rectangle coordinates from points (1 point = 1/72 inch) to absolute pixels
                    int pixelX = (int)Math.Round((double)rect.X * dpiX / 72.0);
                    int pixelY = (int)Math.Round((double)rect.Y * dpiX / 72.0);
                    int pixelWidth = (int)Math.Round((double)rect.Width * dpiX / 72.0);
                    int pixelHeight = (int)Math.Round((double)rect.Height * dpiX / 72.0);

                    // Output barcode details and both point and pixel rectangle values
                    Console.WriteLine($"Code Type: {result.CodeTypeName}");
                    Console.WriteLine($"Code Text: {result.CodeText}");
                    Console.WriteLine($"Region Rectangle (points): X={rect.X}, Y={rect.Y}, W={rect.Width}, H={rect.Height}");
                    Console.WriteLine($"Region Rectangle (pixels): X={pixelX}, Y={pixelY}, W={pixelWidth}, H={pixelHeight}");
                    Console.WriteLine($"Angle: {result.Region.Angle}");
                }
            }
        }

        // Clean up temporary files and directory
        try
        {
            File.Delete(barcodePath);
            Directory.Delete(tempFolder);
        }
        catch
        {
            // Ignored – cleanup failures should not affect program outcome
        }
    }
}