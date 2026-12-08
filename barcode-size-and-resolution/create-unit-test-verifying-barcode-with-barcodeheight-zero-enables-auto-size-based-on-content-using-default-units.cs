// Title: Verify auto‑sizing of Code128 barcode based on content length
// Description: Demonstrates that a barcode generated with default BarCodeHeight (zero) automatically adjusts its width to fit the encoded text.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how the BarcodeGenerator class determines image dimensions without explicit size settings. Developers often need to create barcodes that adapt to varying data lengths, using default units and auto‑size behavior for consistent visual output across different symbologies.
// Prompt: Create unit test verifying barcode with BarCodeHeight zero enables auto‑size based on content, using default units.
// Tags: barcode, code128, autosize, generation, aspose.barcode, unit-test

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Example program that generates Code128 barcodes of different lengths
/// and verifies that the image width grows with the amount of encoded data.
/// </summary>
class Program
{
    /// <summary>
    /// Generates a bitmap for the specified text using the default barcode settings.
    /// No explicit BarCodeHeight or AutoSizeMode is set, allowing the generator to size the image automatically.
    /// </summary>
    /// <param name="codeText">The text to encode in the barcode.</param>
    /// <returns>A <see cref="Bitmap"/> containing the rendered barcode.</returns>
    static Bitmap GenerateBarcode(string codeText)
    {
        Bitmap bitmap;
        // Create a generator for Code128 with the provided text.
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, codeText))
        {
            // Generate the barcode image using default sizing behavior.
            bitmap = generator.GenerateBarCodeImage();
        }
        return bitmap;
    }

    /// <summary>
    /// Entry point of the example. Generates short and long barcodes,
    /// compares their widths, and writes the result to the console.
    /// </summary>
    static void Main()
    {
        const string shortText = "A";
        const string longText = "ABCDEFGHIJKLMNO";

        Bitmap shortBmp = null;
        Bitmap longBmp = null;

        try
        {
            // Generate barcodes for both texts.
            shortBmp = GenerateBarcode(shortText);
            longBmp = GenerateBarcode(longText);

            // Capture the widths of the generated images.
            int shortWidth = shortBmp.Width;
            int longWidth = longBmp.Width;

            // Determine whether the longer text produced a wider image.
            bool widthIncreased = longWidth > shortWidth;

            // Output the widths and test result.
            Console.WriteLine($"Short text width: {shortWidth}");
            Console.WriteLine($"Long text width: {longWidth}");
            Console.WriteLine(widthIncreased ? "PASS: Width adapts to content." : "FAIL: Width does not adapt to content.");
        }
        finally
        {
            // Ensure bitmap resources are disposed properly.
            if (shortBmp != null)
            {
                using (shortBmp) { }
            }
            if (longBmp != null)
            {
                using (longBmp) { }
            }
        }
    }
}