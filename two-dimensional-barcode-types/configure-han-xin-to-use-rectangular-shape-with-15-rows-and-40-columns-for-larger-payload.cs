// Title: Han Xin Barcode Generation with Automatic Version Selection
// Description: Demonstrates generating a Han Xin 2D barcode using Aspose.BarCode with automatic version selection for a large payload.
// Category-Description: This example belongs to the Aspose.BarCode 2D barcode generation category, focusing on Han Xin symbology. It shows how to configure the BarcodeGenerator, set the HanXin version to Auto, and save the resulting image. Developers commonly use these APIs to create QR-like barcodes for data encoding, adjusting version or shape when needed.
// Prompt: Configure Han Xin to use rectangular shape with 15 rows and 40 columns for larger payload.
// Tags: hanxin,barcode,generation,2d,autoversion,aspose.barcode,output-png

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Generates a Han Xin barcode with automatic version selection and saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Creates a temporary output folder, generates the barcode, and writes the file path to the console.
    /// </summary>
    static void Main()
    {
        // Prepare a unique temporary output directory
        string outputDir = Path.Combine(Path.GetTempPath(), "HanXinDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(outputDir);
        string outputPath = Path.Combine(outputDir, "HanXinAuto.png");

        // Create a sample payload large enough to require a bigger barcode version
        string codeText = new string('A', 200);

        // Initialize the Han Xin barcode generator with the payload
        using (var generator = new BarcodeGenerator(EncodeTypes.HanXin, codeText))
        {
            // Han Xin supports only square matrices; rows/columns cannot be set.
            // Enable automatic version selection to choose the smallest square version that fits the payload.
            generator.Parameters.Barcode.HanXin.Version = HanXinVersion.Auto;

            // Generate the barcode image in memory
            using (Bitmap bitmap = generator.GenerateBarCodeImage())
            {
                // Save the generated image as a PNG file
                bitmap.Save(outputPath, ImageFormat.Png);
            }
        }

        // Output the location of the generated barcode image
        Console.WriteLine("Han Xin barcode generated at:");
        Console.WriteLine(outputPath);
    }
}