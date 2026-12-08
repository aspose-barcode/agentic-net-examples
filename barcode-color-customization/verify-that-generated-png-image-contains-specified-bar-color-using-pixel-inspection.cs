// Title: Generate Code128 Barcode with Custom Bar Color and Verify via Pixel Inspection
// Description: This example creates a Code128 barcode PNG image with a specified bar color, saves it, and then inspects the image pixels to confirm the color is present.
// Category-Description: Demonstrates Aspose.BarCode image generation and validation techniques. It uses BarcodeGenerator to set bar color, saves as PNG, and employs Aspose.Drawing Bitmap for pixel-level analysis. Typical for developers needing to programmatically verify barcode appearance, such as color compliance in branding or printing workflows.
// Prompt: Verify that the generated PNG image contains the specified bar color using pixel inspection.
// Tags: barcode, code128, color, verification, png, pixel-inspection, aspose.barcode, aspose.drawing, image-generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Example program that generates a Code128 barcode with a custom bar color,
/// saves it as a PNG file, and verifies the presence of the specified color by
/// inspecting the image pixels.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Performs barcode generation, saves the image,
    /// and validates the bar color through pixel inspection.
    /// </summary>
    static void Main()
    {
        // Define temporary directory and output image path
        string tempDir = Path.GetTempPath();
        string imagePath = Path.Combine(tempDir, "barcode_test.png");

        // Barcode content and desired bar color
        string codeText = "12345678";
        Color targetBarColor = Color.Green;

        // Generate barcode with custom bar color and save as PNG
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Code128, codeText))
        {
            generator.Parameters.Barcode.BarColor = targetBarColor;
            generator.Save(imagePath, BarCodeImageFormat.Png);
        }

        // Ensure the image file was created successfully
        if (!File.Exists(imagePath))
        {
            Console.WriteLine($"Failed to create barcode image at '{imagePath}'.");
            return;
        }

        // Scan the saved image pixel by pixel to find the target bar color
        bool colorFound = false;
        using (Bitmap bitmap = new Bitmap(imagePath))
        {
            int width = bitmap.Width;
            int height = bitmap.Height;

            for (int y = 0; y < height && !colorFound; y++)
            {
                for (int x = 0; x < width && !colorFound; x++)
                {
                    Color pixelColor = bitmap.GetPixel(x, y);
                    if (pixelColor.ToArgb() == targetBarColor.ToArgb())
                    {
                        colorFound = true;
                    }
                }
            }
        }

        // Output verification result
        if (colorFound)
        {
            Console.WriteLine("Verification succeeded: bar color found in the image.");
        }
        else
        {
            Console.WriteLine("Verification failed: bar color not found in the image.");
        }
    }
}