// Title: Barcode FilledBars Property Test
// Description: Demonstrates generating a Code128 barcode with filled and empty bars and verifies that setting FilledBars to false produces empty bar shapes while preserving the image dimensions.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to customize bar appearance using the BarcodeGenerator class and its Parameters.Barcode.FilledBars property. Typical use cases include creating barcodes with hollow bars for visual styling or printing requirements. Developers often need to toggle bar fill, adjust dimensions, and validate output images in automated tests.
// Prompt: Write a unit test that confirms FilledBars false results in empty bar shapes while preserving dimensions.
// Tags: barcode, code128, filledbars, generation, unit-test, aspose.barcode, image-processing

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Program that runs a simple test to compare filled and empty barcode bar images.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates barcodes with filled and empty bars, runs the test, and outputs the result.
    /// </summary>
    static void Main()
    {
        const string codeText = "ASPOSE";

        // Execute the FilledBars test and capture the result.
        bool testPassed = RunFilledBarsTest(codeText);

        // Report the outcome to the console.
        Console.WriteLine(testPassed
            ? "PASSED: FilledBars false produces empty bars with same dimensions."
            : "FAILED: Test did not meet expectations.");
    }

    /// <summary>
    /// Generates two barcodes (filled and empty) and verifies that dimensions match while at least one pixel differs.
    /// </summary>
    /// <param name="codeText">The text to encode in the barcode.</param>
    /// <returns>True if the test conditions are met; otherwise, false.</returns>
    static bool RunFilledBarsTest(string codeText)
    {
        // Generate barcode with filled bars (default true) and capture its dimensions.
        Bitmap filledBitmap;
        int filledWidth, filledHeight;
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, codeText))
        {
            generator.Parameters.Barcode.XDimension.Pixels = 2f;
            generator.Parameters.Barcode.FilledBars = true;
            using (filledBitmap = generator.GenerateBarCodeImage())
            {
                filledWidth = filledBitmap.Width;
                filledHeight = filledBitmap.Height;
                // Clone bitmap to keep it after disposing the generator.
                filledBitmap = (Bitmap)filledBitmap.Clone();
            }
        }

        // Generate barcode with empty bars (FilledBars = false) and capture its dimensions.
        Bitmap emptyBitmap;
        int emptyWidth, emptyHeight;
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, codeText))
        {
            generator.Parameters.Barcode.XDimension.Pixels = 2f;
            generator.Parameters.Barcode.FilledBars = false;
            using (emptyBitmap = generator.GenerateBarCodeImage())
            {
                emptyWidth = emptyBitmap.Width;
                emptyHeight = emptyBitmap.Height;
                // Clone bitmap to keep it after disposing the generator.
                emptyBitmap = (Bitmap)emptyBitmap.Clone();
            }
        }

        // Verify that both images have identical dimensions.
        if (filledWidth != emptyWidth || filledHeight != emptyHeight)
            return false;

        // Verify that at least one pixel differs: filled bar pixel should be black, empty bar pixel should not be black.
        bool differenceFound = false;
        for (int y = 0; y < filledHeight && !differenceFound; y++)
        {
            for (int x = 0; x < filledWidth && !differenceFound; x++)
            {
                var filledColor = filledBitmap.GetPixel(x, y);
                var emptyColor = emptyBitmap.GetPixel(x, y);
                bool filledIsBlack = filledColor.ToArgb() == Aspose.Drawing.Color.Black.ToArgb();
                bool emptyIsBlack = emptyColor.ToArgb() == Aspose.Drawing.Color.Black.ToArgb();

                if (filledIsBlack && !emptyIsBlack)
                {
                    differenceFound = true;
                }
            }
        }

        // Dispose of bitmap resources.
        using (filledBitmap) { }
        using (emptyBitmap) { }

        return differenceFound;
    }
}