// Title: Han Xin Barcode Generation with Quiet Zone Validation
// Description: Demonstrates generating a Han Xin barcode, configuring module size and quiet zone padding, and verifying that the quiet zone meets scanner requirements.
// Category-Description: This example belongs to the Aspose.BarCode generation category, showcasing how to use the BarcodeGenerator class with EncodeTypes.HanXin. It covers setting XDimension, applying padding for quiet zones, saving the barcode as an image, and performing validation checks—common tasks for developers creating high‑reliability barcodes for scanning applications.
// Prompt: Validate that generated Han Xin barcode meets required quiet zone dimensions for scanner reliability.
// Tags: hanxin, barcode, quiet zone, validation, aspose.barcode, image generation, png

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Example program that generates a Han Xin barcode, applies quiet zone padding,
/// saves the image, and validates that the quiet zone meets the required dimensions.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates the barcode, saves it, and performs quiet zone validation.
    /// </summary>
    static void Main()
    {
        // ------------------------------------------------------------
        // Prepare a temporary folder for the generated barcode image
        // ------------------------------------------------------------
        string tempFolder = Path.Combine(Path.GetTempPath(), "HanXinQuietZoneDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        // ------------------------------------------------------------
        // Define barcode parameters
        // ------------------------------------------------------------
        string codeText = "Sample123";          // Text to encode in the barcode
        float xDimPixels = 2f;                  // Module size (XDimension) in pixels
        float quietZonePixels = 20f;            // Desired quiet zone padding in pixels (example value)

        // ------------------------------------------------------------
        // Generate the Han Xin barcode with specified settings
        // ------------------------------------------------------------
        using (var generator = new BarcodeGenerator(EncodeTypes.HanXin, codeText))
        {
            // Set the module size (XDimension)
            generator.Parameters.Barcode.XDimension.Pixels = xDimPixels;

            // Apply quiet zone padding on all sides
            generator.Parameters.Barcode.Padding.Left.Pixels   = quietZonePixels;
            generator.Parameters.Barcode.Padding.Right.Pixels  = quietZonePixels;
            generator.Parameters.Barcode.Padding.Top.Pixels    = quietZonePixels;
            generator.Parameters.Barcode.Padding.Bottom.Pixels = quietZonePixels;

            // Save the generated barcode as a PNG image
            string imagePath = Path.Combine(tempFolder, "HanXin.png");
            generator.Save(imagePath, BarCodeImageFormat.Png);

            // ------------------------------------------------------------
            // Validation: Ensure quiet zone meets the minimum requirement
            // Required quiet zone = 10 * XDimension (as per scanner guidelines)
            // ------------------------------------------------------------
            float requiredQuietZone = 10f * generator.Parameters.Barcode.XDimension.Pixels;

            bool leftOk   = generator.Parameters.Barcode.Padding.Left.Pixels   >= requiredQuietZone;
            bool rightOk  = generator.Parameters.Barcode.Padding.Right.Pixels  >= requiredQuietZone;
            bool topOk    = generator.Parameters.Barcode.Padding.Top.Pixels    >= requiredQuietZone;
            bool bottomOk = generator.Parameters.Barcode.Padding.Bottom.Pixels >= requiredQuietZone;

            // Output diagnostic information
            Console.WriteLine($"Generated barcode saved to: {imagePath}");
            Console.WriteLine($"XDimension (pixels): {generator.Parameters.Barcode.XDimension.Pixels}");
            Console.WriteLine($"Required quiet zone (pixels): {requiredQuietZone}");
            Console.WriteLine($"Actual padding - Left: {generator.Parameters.Barcode.Padding.Left.Pixels}, Right: {generator.Parameters.Barcode.Padding.Right.Pixels}, Top: {generator.Parameters.Barcode.Padding.Top.Pixels}, Bottom: {generator.Parameters.Barcode.Padding.Bottom.Pixels}");

            // Report validation result
            if (leftOk && rightOk && topOk && bottomOk)
            {
                Console.WriteLine("Quiet zone validation passed: all sides meet the required dimensions.");
            }
            else
            {
                Console.WriteLine("Quiet zone validation failed: one or more sides are below the required dimensions.");
            }
        }

        // ------------------------------------------------------------
        // Optional clean‑up: delete the temporary folder if desired
        // ------------------------------------------------------------
        // Directory.Delete(tempFolder, true);
    }
}