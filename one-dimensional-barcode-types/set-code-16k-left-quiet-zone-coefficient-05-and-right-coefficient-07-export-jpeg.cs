// Title: Generate Code 16K barcode with custom quiet zone coefficients and save as JPEG
// Description: Demonstrates how to set left and right quiet zone coefficients for a Code 16K barcode and export the result as a JPEG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating the use of BarcodeGenerator, EncodeTypes, and barcode parameter settings. It shows how developers can customize quiet zone dimensions—a common requirement for precise barcode placement—and export the barcode to common image formats such as JPEG. Ideal for applications needing fine‑tuned barcode rendering.
// Prompt: Set Code 16K left quiet zone coefficient 0.5 and right coefficient 0.7, export JPEG.
// Tags: code16k, quietzone, barcode, generation, jpeg, aspose.barcode, csharp

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that creates a Code 16K barcode with custom quiet zone coefficients
/// and saves it as a JPEG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Desired quiet zone coefficients (left and right)
        const double leftCoefDesired = 0.5;
        const double rightCoefDesired = 0.7;

        // Minimum allowed coefficients for validation
        const int leftMin = 10;
        const int rightMin = 1;

        // Validate that the requested coefficients meet the minimum requirements
        if (leftCoefDesired < leftMin || rightCoefDesired < rightMin)
        {
            Console.WriteLine($"Requested quiet zone coefficients are below allowed minimums (left >= {leftMin}, right >= {rightMin}). Operation aborted.");
            return;
        }

        // Prepare output directory and file path
        string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "Output");
        Directory.CreateDirectory(outputDir);
        string outputPath = Path.Combine(outputDir, "Code16K_QZ.jpg");

        // Create and configure the barcode generator
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Code16K, "Aspose.Barcode"))
        {
            // Set basic barcode appearance
            generator.Parameters.Barcode.XDimension.Pixels = 2;

            // Apply custom quiet zone coefficients (cast to int as required by the API)
            generator.Parameters.Barcode.Code16K.QuietZoneLeftCoef = (int)leftCoefDesired;
            generator.Parameters.Barcode.Code16K.QuietZoneRightCoef = (int)rightCoefDesired;

            // Save the generated barcode as a JPEG image
            generator.Save(outputPath, BarCodeImageFormat.Jpeg);
        }

        // Inform the user where the barcode image was saved
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}