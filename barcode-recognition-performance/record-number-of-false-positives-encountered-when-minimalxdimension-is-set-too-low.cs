// Title: Detecting false positives when MinimalXDimension is set too low
// Description: Demonstrates how a low MinimalXDimension value can cause a barcode reader to report false positives on a blank image.
// Category-Description: This example belongs to the Aspose.BarCode recognition category, showcasing the use of BarCodeReader, QualitySettings, and XDimensionMode to fine‑tune barcode detection. Typical scenarios include scanning documents or images where developers need to avoid spurious detections by adjusting MinimalXDimension. The snippet helps developers understand the impact of overly aggressive settings on false positive rates.
// Prompt: Record the number of false positives encountered when MinimalXDimension is set too low.
// Tags: barcode, false-positive, minimalxdimension, coderecognition, aspose.barcode, c#

using System;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Example program that measures false positive detections when MinimalXDimension is configured too low.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates a blank image, configures a low MinimalXDimension,
    /// reads barcodes, and reports the number of false positives detected.
    /// </summary>
    static void Main()
    {
        // Create a blank white bitmap (200x200 pixels) – no barcode present.
        using (var blankBitmap = new Bitmap(200, 200))
        {
            // Fill the bitmap with white color.
            using (var graphics = Graphics.FromImage(blankBitmap))
            {
                graphics.Clear(Color.White);
            }

            // Specify the barcode type we are interested in decoding (Code128 in this case).
            BaseDecodeType decodeType = DecodeType.Code128;

            // Initialize the barcode reader with the blank image and the chosen decode type.
            using (var reader = new BarCodeReader(blankBitmap, decodeType))
            {
                // Configure quality settings to use MinimalXDimension mode.
                reader.QualitySettings.XDimension = XDimensionMode.UseMinimalXDimension;
                // Intentionally set MinimalXDimension to a very low value to provoke false positives.
                reader.QualitySettings.MinimalXDimension = 1f;

                // Attempt to read barcodes from the blank image.
                BarCodeResult[] results = reader.ReadBarCodes();

                // The number of results returned represents false positive detections.
                int falsePositives = results.Length;

                // Output the count of false positives to the console.
                Console.WriteLine($"False positives with MinimalXDimension=1: {falsePositives}");
            }
        }
    }
}