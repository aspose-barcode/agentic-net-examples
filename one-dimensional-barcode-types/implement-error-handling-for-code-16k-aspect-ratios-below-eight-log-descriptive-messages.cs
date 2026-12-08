// Title: Generate Code 16K Barcodes with Aspect Ratio Validation and Error Handling
// Description: This example creates Code 16K barcodes, validates that the aspect ratio meets the minimum requirement of 8, and logs warnings or errors accordingly.
// Category-Description: Demonstrates Aspose.BarCode barcode generation focusing on Code 16K symbology. Shows how to configure X‑Dimension, set the AspectRatio property, handle invalid ratios, and catch generation exceptions. Useful for developers needing to produce high‑density barcodes with specific size constraints.
// Prompt: Implement error handling for Code 16K aspect ratios below eight, log descriptive messages.
// Tags: barcode, code16k, aspectratio, errorhandling, generation, png, aspose.barcode, c#

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates Code 16K barcodes with validated aspect ratios,
/// demonstrating error handling and logging using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Generates barcodes for a set of aspect ratios,
    /// skips ratios below the recommended minimum, and logs outcomes.
    /// </summary>
    static void Main()
    {
        // Define a temporary output folder with a unique name.
        string outputFolder = Path.Combine(Path.GetTempPath(), "Code16K_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(outputFolder);

        // Aspect ratios to test; values below 8 will be skipped.
        float[] aspectRatios = new float[] { 5f, 7.5f, 8f, 10f };

        // Iterate over each aspect ratio.
        foreach (float ratio in aspectRatios)
        {
            // Validate the aspect ratio against the minimum recommended value.
            if (ratio < 8f)
            {
                Console.WriteLine($"Warning: Aspect ratio {ratio} is below the recommended minimum of 8 for Code 16K. Skipping generation.");
                continue;
            }

            try
            {
                // Initialize the barcode generator for Code 16K with sample text.
                using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Code16K, "SampleText"))
                {
                    // Set barcode visual parameters.
                    generator.Parameters.Barcode.XDimension.Pixels = 2;
                    generator.Parameters.Barcode.Code16K.AspectRatio = ratio;

                    // Build the output file path.
                    string filePath = Path.Combine(outputFolder, $"Code16K_Aspect_{ratio}.png");

                    // Save the generated barcode as a PNG image.
                    generator.Save(filePath, BarCodeImageFormat.Png);
                    Console.WriteLine($"Generated barcode with aspect ratio {ratio} at {filePath}");
                }
            }
            catch (Exception ex)
            {
                // Log any errors that occur during barcode generation.
                Console.WriteLine($"Error generating barcode with aspect ratio {ratio}: {ex.Message}");
            }
        }

        // Indicate that processing of all aspect ratios is complete.
        Console.WriteLine("Processing completed.");
    }
}