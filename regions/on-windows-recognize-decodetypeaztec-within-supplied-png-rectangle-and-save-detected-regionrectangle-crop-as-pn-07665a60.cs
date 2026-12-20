// Title: Detect and Crop Aztec Barcode from PNG using Aspose.BarCode and System.Drawing
// Description: Generates an Aztec barcode, searches for it within a specified rectangle, and saves the detected region as a PNG file.
// Category-Description: This example demonstrates Aspose.BarCode barcode recognition on Windows using System.Drawing. It shows how to generate an Aztec barcode, define a search rectangle, recognize the barcode with BarCodeReader, and extract the detected region as a cropped PNG. Key API classes include BarcodeGenerator, BarCodeReader, BarCodeResult, and Aspose.Drawing.Bitmap. Typical use cases involve automated scanning, image preprocessing, and extracting barcode images for further processing.
// Prompt: On Windows, recognize DecodeType.Aztec within a supplied PNG rectangle and save the detected Region.Rectangle crop as PNG using System.Drawing.
// Tags: aztec, barcode recognition, png, system.drawing, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Demonstrates generating an Aztec barcode, recognizing it within a defined rectangle,
/// and saving the detected region as a PNG image using Aspose.BarCode and System.Drawing.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates a barcode, searches for it, and writes the detected region to disk.
    /// </summary>
    static void Main()
    {
        // Prepare a sample Aztec barcode image in memory
        string barcodeText = "SampleAztec123";
        using (var generator = new BarcodeGenerator(EncodeTypes.Aztec, barcodeText))
        {
            using (var barcodeStream = new MemoryStream())
            {
                // Save the generated barcode to a memory stream in PNG format
                generator.Save(barcodeStream, BarCodeImageFormat.Png);
                barcodeStream.Position = 0;

                // Load the generated image as an Aspose.Drawing.Bitmap
                using (var bitmap = new Bitmap(barcodeStream))
                {
                    // Define a rectangle that covers the whole image (could be any sub‑region)
                    var searchRect = new Rectangle(0, 0, bitmap.Width, bitmap.Height);

                    // Crop the bitmap to the search rectangle (here it's the whole image)
                    using (var searchBitmap = bitmap.Clone(searchRect, bitmap.PixelFormat))
                    {
                        // Set the decode type to Aztec for recognition
                        BaseDecodeType decodeType = DecodeType.Aztec;

                        // Initialize the barcode reader with the cropped bitmap and decode type
                        using (var reader = new BarCodeReader(searchBitmap, decodeType))
                        {
                            bool found = false;

                            // Iterate through all detected barcodes
                            foreach (BarCodeResult result in reader.ReadBarCodes())
                            {
                                Console.WriteLine($"Detected barcode type: {result.CodeTypeName}");
                                Console.WriteLine($"Data: {result.CodeText}");

                                // Retrieve the bounding rectangle of the detected region
                                var regionRect = result.Region.Rectangle;

                                // Crop the detected region from the search bitmap
                                using (var detectedCrop = searchBitmap.Clone(
                                    new Rectangle(
                                        (int)regionRect.X,
                                        (int)regionRect.Y,
                                        (int)regionRect.Width,
                                        (int)regionRect.Height),
                                    searchBitmap.PixelFormat))
                                {
                                    // Define output path for the cropped PNG
                                    string outputPath = Path.Combine(Path.GetTempPath(), "DetectedAztec.png");

                                    // Save the cropped region as a PNG file
                                    using (var outStream = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
                                    {
                                        detectedCrop.Save(outStream, ImageFormat.Png);
                                    }

                                    Console.WriteLine($"Detected region saved to: {outputPath}");
                                }

                                found = true;
                            }

                            if (!found)
                            {
                                Console.WriteLine("No Aztec barcode detected in the specified rectangle.");
                            }
                        }
                    }
                }
            }
        }
    }
}