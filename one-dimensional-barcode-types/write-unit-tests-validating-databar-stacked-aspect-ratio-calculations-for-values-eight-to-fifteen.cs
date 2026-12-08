// Title: Validate DataBar Stacked Aspect Ratio Height Consistency
// Description: Demonstrates how to generate DataBar Stacked Omni‑Directional barcodes with varying aspect ratios and verifies that the resulting image height never decreases as the ratio increases.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, focusing on DataBar symbologies. It showcases the use of BarcodeGenerator, EncodeTypes, and the DataBar aspect ratio parameter to produce bitmap images. Developers often need to ensure consistent visual scaling when adjusting aspect ratios for printing or UI rendering, making this pattern useful for testing and quality assurance.
// Prompt: Write unit tests validating DataBar stacked aspect ratio calculations for values eight to fifteen.
// Tags: databar, stacked, aspectratio, barcode, generation, aspose.barcode, bitmap

using System;
using System.Collections.Generic;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Example program that iterates through DataBar stacked aspect ratios (8‑15),
/// generates a barcode image for each, and checks that the image height does not decrease.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates barcodes with different aspect ratios and reports validation results.
    /// </summary>
    static void Main()
    {
        // Fixed barcode data and X‑dimension (pixel size of a single module)
        const string codeText = "(01)12345678901231";
        const float xDimPixels = 2f;

        bool allPassed = true;          // Tracks overall test success
        int previousHeight = -1;        // Stores height from the previous iteration

        // Loop through aspect ratios 8 through 15 inclusive
        for (int ratio = 8; ratio <= 15; ratio++)
        {
            // Generate barcode image and obtain its height in pixels
            int height = GenerateBarcodeHeight(codeText, xDimPixels, ratio);
            Console.WriteLine($"AspectRatio {ratio}: Height = {height}");

            // Verify that height does not decrease compared to the previous ratio
            if (previousHeight != -1 && height < previousHeight)
            {
                Console.WriteLine($"[FAIL] Height decreased from ratio {ratio - 1} to {ratio}");
                allPassed = false;
            }

            previousHeight = height; // Update for next comparison
        }

        // Output final test result
        Console.WriteLine(allPassed ? "All aspect ratio tests passed." : "Aspect ratio tests failed.");
    }

    /// <summary>
    /// Generates a DataBar Stacked Omni‑Directional barcode image with the specified parameters
    /// and returns its bitmap height.
    /// </summary>
    /// <param name="codeText">The data to encode in the barcode.</param>
    /// <param name="xDimensionPixels">The X‑dimension (module width) in pixels.</param>
    /// <param name="aspectRatio">The DataBar aspect ratio to apply.</param>
    /// <returns>The height of the generated barcode image in pixels.</returns>
    static int GenerateBarcodeHeight(string codeText, float xDimensionPixels, int aspectRatio)
    {
        // Initialize generator with the desired symbology and data
        using (var generator = new BarcodeGenerator(EncodeTypes.DatabarStackedOmniDirectional, codeText))
        {
            // Configure barcode appearance
            generator.Parameters.Barcode.XDimension.Pixels = xDimensionPixels;
            generator.Parameters.Barcode.DataBar.AspectRatio = aspectRatio;

            // Generate the image and retrieve its height
            using (Aspose.Drawing.Bitmap bitmap = generator.GenerateBarCodeImage())
            {
                return bitmap.Height;
            }
        }
    }
}