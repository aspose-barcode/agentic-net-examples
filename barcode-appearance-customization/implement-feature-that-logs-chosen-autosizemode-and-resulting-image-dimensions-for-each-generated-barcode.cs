// Title: Barcode AutoSizeMode Demonstration
// Description: This example generates Code128 barcodes using different AutoSizeMode settings and logs the resulting image dimensions, illustrating how auto‑sizing influences output size.
// Category-Description: Demonstrates Aspose.BarCode generation features, focusing on the AutoSizeMode property of BarcodeGenerator.Parameters. Typical use cases include adjusting barcode image dimensions for various display or printing requirements. Developers working with barcode creation, image export, and size optimization will find this pattern useful.
// Prompt: Implement a feature that logs the chosen AutoSizeMode and resulting image dimensions for each generated barcode.
// Tags: barcode, autosizemode, generation, image, png, aspose.barcode, code128, dimensions

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Demonstrates how different <see cref="AutoSizeMode"/> settings affect the size of generated barcode images.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the demo. Generates barcodes with various AutoSizeMode values,
    /// logs the selected mode and resulting image dimensions, and saves the images to a temporary folder.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary directory for the output images
        string outputDir = Path.Combine(Path.GetTempPath(), "BarcodeAutoSizeDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(outputDir);

        // Barcode content and base XDimension (module width)
        const string codeText = "1234567890";

        // AutoSizeMode options to be tested
        AutoSizeMode[] modes = new AutoSizeMode[]
        {
            AutoSizeMode.None,
            AutoSizeMode.Interpolation,
            AutoSizeMode.Nearest
        };

        // Iterate over each AutoSizeMode, generate a barcode, log dimensions, and save the image
        foreach (AutoSizeMode mode in modes)
        {
            using (var generator = new BarcodeGenerator(EncodeTypes.Code128, codeText))
            {
                // Apply common generation parameters
                generator.Parameters.AutoSizeMode = mode;               // Set the current AutoSizeMode
                generator.Parameters.ImageWidth.Pixels = 300f;          // Desired image width before auto‑sizing
                generator.Parameters.ImageHeight.Pixels = 150f;         // Desired image height before auto‑sizing
                generator.Parameters.Barcode.XDimension.Pixels = 3f;    // Width of a single barcode module

                // Generate the barcode image
                using (Bitmap bitmap = generator.GenerateBarCodeImage())
                {
                    int width = bitmap.Width;   // Actual width after auto‑sizing
                    int height = bitmap.Height; // Actual height after auto‑sizing

                    // Log the mode and resulting dimensions
                    Console.WriteLine($"AutoSizeMode: {mode}, Image Width: {width}px, Image Height: {height}px");

                    // Save the image as PNG
                    string filePath = Path.Combine(outputDir, $"barcode_{mode}.png");
                    bitmap.Save(filePath, ImageFormat.Png);
                }
            }
        }

        // Inform the user where the images were saved
        Console.WriteLine($"Barcodes saved to: {outputDir}");
    }
}