// Title: Compare Swiss QR Code dimensions and file size with varying margins and module sizes
// Description: Demonstrates how to generate Swiss QR Code barcodes with different margin and module size settings, then reports the resulting image dimensions and file size.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, focusing on Swiss QR Code (QR Bill) creation. It showcases the ComplexBarcodeGenerator, SwissQRCodetext, and related parameter settings such as padding and XDimension. Developers often need to adjust visual appearance and file size for QR codes in payment applications, and this snippet illustrates how to measure those effects.
// Prompt: Compare Swiss QR Code image dimensions and file size using different margin and module size configurations.
// Tags: swiss qr code, qr bill, barcode generation, image dimensions, file size, margin, module size, aspnet.barcode, complexbarcodegenerator

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.ComplexBarcode;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Demonstrates generating Swiss QR Code barcodes with varying margin and module size configurations,
/// and outputs their image dimensions and file sizes.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates barcodes for each configuration, prints details, and saves images.
    /// </summary>
    static void Main()
    {
        // Prepare a temporary output folder for the generated barcode images
        string outputDir = Path.Combine(Path.GetTempPath(), "SwissQRComparison_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(outputDir);

        // Define the sets of margin (in pixels) and module size (in pixels) to test
        int[] margins = { 5, 10 };
        float[] moduleSizes = { 2f, 4f };

        // Iterate over each combination of margin and module size
        foreach (int margin in margins)
        {
            foreach (float moduleSize in moduleSizes)
            {
                // Build a unique file name for the current configuration
                string fileName = $"SwissQR_Margin{margin}_Module{moduleSize}.png";
                string filePath = Path.Combine(outputDir, fileName);

                // Generate the Swiss QR Code and retrieve its dimensions and file size
                GenerateSwissQR(filePath, margin, moduleSize, out int width, out int height, out long fileSize);

                // Output the results to the console
                Console.WriteLine($"File: {fileName}");
                Console.WriteLine($"  Margin (pixels): {margin}");
                Console.WriteLine($"  Module size (pixels): {moduleSize}");
                Console.WriteLine($"  Dimensions: {width}x{height}");
                Console.WriteLine($"  File size: {fileSize} bytes");
                Console.WriteLine();
            }
        }

        // Inform the user where the barcode images have been saved
        Console.WriteLine($"Barcodes saved to: {outputDir}");
    }

    /// <summary>
    /// Generates a Swiss QR Code (QR Bill) image with specified margin and module size,
    /// writes the image to the given path, and returns its dimensions and file size.
    /// </summary>
    /// <param name="outputPath">Full file path where the PNG image will be saved.</param>
    /// <param name="marginPixels">Padding (margin) to apply on all sides, in pixels.</param>
    /// <param name="moduleSizePixels">Size of a single QR module (dot), in pixels.</param>
    /// <param name="imageWidth">Output image width in pixels.</param>
    /// <param name="imageHeight">Output image height in pixels.</param>
    /// <param name="fileSize">Output file size in bytes.</param>
    static void GenerateSwissQR(string outputPath, int marginPixels, float moduleSizePixels, out int imageWidth, out int imageHeight, out long fileSize)
    {
        // Create Swiss QR Code data (QR Bill) with sample payment information
        SwissQRCodetext swissQRCode = new SwissQRCodetext();
        swissQRCode.Bill.Version = SwissQRBill.QrBillStandardVersion.V2_0;
        swissQRCode.Bill.Account = "CH4431999123000889012";
        swissQRCode.Bill.Amount = 1000.25m;
        swissQRCode.Bill.Currency = "CHF";
        swissQRCode.Bill.Reference = "210000000003139471430009017";
        swissQRCode.Bill.Creditor = new Address
        {
            Name = "John Doe",
            CountryCode = "CH"
        };

        // Initialize the complex barcode generator with the Swiss QR Code data
        using (ComplexBarcodeGenerator generator = new ComplexBarcodeGenerator(swissQRCode))
        {
            // Apply the specified margin (padding) on all four sides
            generator.Parameters.Barcode.Padding.Left.Point = (float)marginPixels;
            generator.Parameters.Barcode.Padding.Top.Point = (float)marginPixels;
            generator.Parameters.Barcode.Padding.Right.Point = (float)marginPixels;
            generator.Parameters.Barcode.Padding.Bottom.Point = (float)marginPixels;

            // Set the module (dot) size for the QR code
            generator.Parameters.Barcode.XDimension.Pixels = moduleSizePixels;

            // Render the barcode to a memory stream in PNG format
            using (MemoryStream ms = new MemoryStream())
            {
                generator.Save(ms, BarCodeImageFormat.Png);
                fileSize = ms.Length; // Capture the file size in bytes

                // Reset stream position to read the image dimensions
                ms.Position = 0;
                using (Image img = Image.FromStream(ms))
                {
                    imageWidth = img.Width;
                    imageHeight = img.Height;
                }

                // Save the PNG image to the specified file path for reference
                ms.Position = 0;
                using (FileStream fs = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
                {
                    ms.CopyTo(fs);
                }
            }
        }
    }
}