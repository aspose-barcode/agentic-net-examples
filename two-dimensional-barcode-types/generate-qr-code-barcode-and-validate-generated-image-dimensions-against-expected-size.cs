// Title: Generate QR Code and Validate Image Dimensions
// Description: This example creates a QR Code barcode, saves it as a PNG file, and verifies that the generated image is square and has positive dimensions.
// Category-Description: Demonstrates Aspose.BarCode barcode generation and basic image validation. The example uses BarcodeGenerator (EncodeTypes.QR) to produce a QR Code, saves it with BarCodeImageFormat.Png, and then loads the image via Aspose.Drawing.Bitmap to inspect its width and height. Developers working with barcode creation, image output, or automated quality checks can use this pattern to ensure generated barcodes meet expected size criteria.
// Prompt: Generate a QR Code barcode and validate generated image dimensions against expected size.
// Tags: qr code, barcode generation, image validation, png, aspose.barcode, aspose.drawing

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Example program that generates a QR Code barcode, saves it as a PNG image,
/// and validates that the resulting image dimensions are square and positive.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Performs barcode generation, saves the image,
    /// validates its dimensions, and cleans up the temporary file.
    /// </summary>
    static void Main()
    {
        // Define the temporary output file path for the generated QR Code image.
        string outputPath = Path.Combine(Path.GetTempPath(), "qr_generated.png");

        // ------------------------------------------------------------
        // Generate QR Code barcode
        // ------------------------------------------------------------
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.QR, "Aspose QR Code Test"))
        {
            // Set the size of a single QR module (pixel dimension).
            generator.Parameters.Barcode.XDimension.Pixels = 4;

            // Save the generated barcode image to the specified PNG file.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // ------------------------------------------------------------
        // Validate that the image file was created successfully
        // ------------------------------------------------------------
        if (!File.Exists(outputPath))
        {
            Console.WriteLine("Error: Generated barcode image file not found.");
            return;
        }

        // ------------------------------------------------------------
        // Load the image and check its dimensions
        // ------------------------------------------------------------
        using (Bitmap bitmap = new Bitmap(outputPath))
        {
            int width = bitmap.Width;
            int height = bitmap.Height;

            Console.WriteLine($"Generated QR Code image size: {width}x{height}");

            // QR Code images should be square; also ensure dimensions are positive.
            if (width != height)
            {
                Console.WriteLine("Validation failed: Width and height are not equal.");
            }
            else if (width <= 0 || height <= 0)
            {
                Console.WriteLine("Validation failed: Image dimensions are non-positive.");
            }
            else
            {
                Console.WriteLine("Image dimension validation passed.");
            }
        }

        // ------------------------------------------------------------
        // Clean up the temporary file (optional)
        // ------------------------------------------------------------
        try
        {
            File.Delete(outputPath);
        }
        catch
        {
            // Suppress any exceptions during cleanup; the file may be in use or already deleted.
        }
    }
}