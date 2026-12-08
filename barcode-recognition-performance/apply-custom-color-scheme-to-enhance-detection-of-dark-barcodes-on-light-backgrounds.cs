// Title: Custom Color Scheme for Dark Barcodes on Light Backgrounds
// Description: Demonstrates how to generate a Code128 barcode with black bars on a white background and read it using Aspose.BarCode with enhanced recognition settings.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation and recognition category. It showcases the use of BarcodeGenerator for creating barcodes, BarCodeReader for decoding, and quality settings for handling background complexities. Developers often need to customize colors for better contrast and adjust recognition parameters when working with varied image backgrounds.
// Prompt: Apply a custom color scheme to enhance detection of dark barcodes on light backgrounds.
// Tags: code128, barcode generation, barcode recognition, png, aspose.barcode, aspose.drawing

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;

/// <summary>
/// Demonstrates applying a custom color scheme to a barcode and reading it with Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates a Code128 barcode with black bars on a white background, saves it, and reads it back.
    /// </summary>
    static void Main()
    {
        // Prepare a unique temporary output directory
        string outputDir = Path.Combine(Path.GetTempPath(), "BarcodeDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(outputDir);
        string barcodePath = Path.Combine(outputDir, "custom_color_barcode.png");

        // Generate a barcode with dark bars on a light background
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "1234567890"))
        {
            // Set the bar (foreground) color to black and the background color to white
            generator.Parameters.Barcode.BarColor = Color.Black;
            generator.Parameters.BackColor = Color.White;

            // Optional: adjust the module (X) size for better visibility
            generator.Parameters.Barcode.XDimension.Point = 2f;

            // Save the generated barcode as a PNG image
            generator.Save(barcodePath, BarCodeImageFormat.Png);
        }

        // Verify that the barcode image file was created successfully
        if (!File.Exists(barcodePath))
        {
            Console.WriteLine("Failed to generate barcode image.");
            return;
        }

        // Read the barcode using enhanced recognition settings
        using (var reader = new BarCodeReader(barcodePath, DecodeType.Code128))
        {
            // Enable handling of complex backgrounds (useful for colored or patterned backgrounds)
            reader.QualitySettings.ComplexBackground = ComplexBackgroundMode.Enabled;

            // Inverse image processing is not needed for dark-on-light images
            reader.QualitySettings.InverseImage = InverseImageMode.Disabled;

            // Perform the barcode reading operation
            BarCodeResult[] results = reader.ReadBarCodes();
            Console.WriteLine($"Barcodes read: {results.Length}");

            // Output each decoded barcode's type and text
            foreach (BarCodeResult result in results)
            {
                Console.WriteLine($"{result.CodeTypeName}: {result.CodeText}");
            }
        }

        // Optional cleanup: delete the temporary directory and its contents
        // Directory.Delete(outputDir, true);
    }
}