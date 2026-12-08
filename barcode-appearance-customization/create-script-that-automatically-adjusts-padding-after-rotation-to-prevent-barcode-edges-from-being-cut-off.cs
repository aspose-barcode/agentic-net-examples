// Title: Adjust barcode padding after rotation to avoid clipping
// Description: Demonstrates how to generate a rotated Code128 barcode with sufficient padding on all sides to prevent the barcode edges from being cut off in the resulting image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, showcasing the use of BarcodeGenerator, EncodeTypes, and barcode parameter settings such as rotation and padding. Developers often need to rotate barcodes for design purposes while ensuring the full barcode remains visible; this snippet illustrates the typical approach for handling padding adjustments in image output.
// Prompt: Create a script that automatically adjusts padding after rotation to prevent barcode edges from being cut off.
// Tags: barcode symbology, rotation, padding, png, barcodegenerator, generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Generates a rotated Code128 barcode with generous padding to ensure no clipping occurs.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Creates a temporary output folder, configures barcode settings,
    /// generates the barcode image, and saves it to disk.
    /// </summary>
    static void Main()
    {
        // Prepare a unique temporary output directory
        string outputDir = Path.Combine(Path.GetTempPath(), "BarcodePaddingDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(outputDir);

        // Define barcode content and visual parameters
        string codeText = "ASPOSE12345";
        float rotationAngle = 45f; // Rotation in degrees
        float paddingPoints = 50f; // Padding in points to avoid clipping

        // Create and configure the barcode generator
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, codeText))
        {
            // Apply rotation to the barcode
            generator.Parameters.RotationAngle = rotationAngle;

            // Set uniform padding on all four sides
            generator.Parameters.Barcode.Padding.Left.Point = paddingPoints;
            generator.Parameters.Barcode.Padding.Top.Point = paddingPoints;
            generator.Parameters.Barcode.Padding.Right.Point = paddingPoints;
            generator.Parameters.Barcode.Padding.Bottom.Point = paddingPoints;

            // Optional: make the border visible to illustrate the effect of padding
            generator.Parameters.Border.Visible = true;
            generator.Parameters.Border.Width.Point = 1f;

            // Save the generated barcode as a PNG image
            string outputPath = Path.Combine(outputDir, "RotatedWithPadding.png");
            generator.Save(outputPath, BarCodeImageFormat.Png);
            Console.WriteLine("Barcode saved to: " + outputPath);
        }

        // Optional cleanup: delete the temporary folder after use
        // Directory.Delete(outputDir, true);
    }
}