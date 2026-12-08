// Title: Validate Detected Barcode Symbologies in a Mixed Image
// Description: The example creates several barcode images, merges them into a single picture, reads the combined image and checks that each expected symbology type is detected.
// Category-Description: This sample belongs to the Aspose.BarCode generation and recognition category. It demonstrates how to use BarcodeGenerator to create barcodes, combine images with Aspose.Drawing, and employ BarCodeReader with DecodeType.AllSupportedTypes to recognize multiple symbologies in one image. Developers often need to generate test data, batch‑process mixed barcode scans, or verify that recognition pipelines correctly identify all expected types.
// Prompt: Validate that FoundBarCodes collection contains expected symbology types after processing a mixed barcode image.
// Tags: barcode, symbology, generation, recognition, mixed-image, validation, aspose.barcode

using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Demonstrates generating multiple barcodes, combining them, and validating detected symbologies.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates barcodes, creates a mixed image, validates detected symbologies, and cleans up temporary files.
    /// </summary>
    static void Main()
    {
        // Create a temporary folder for all generated files
        string tempFolder = Path.Combine(Path.GetTempPath(), "MixedBarcode_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        // Define barcode specifications (type, text, output file name)
        var specs = new List<(BaseEncodeType Encode, string Text, string FileName)>
        {
            (EncodeTypes.Code128, "ABC123", "code128.png"),
            (EncodeTypes.QR, "https://example.com", "qr.png"),
            (EncodeTypes.DataMatrix, "DM12345", "datamatrix.png"),
            (EncodeTypes.Pdf417, "PDF417 Sample Text", "pdf417.png")
        };

        var imagePaths = new List<string>();

        // Generate individual barcode images and collect their paths
        foreach (var spec in specs)
        {
            string filePath = Path.Combine(tempFolder, spec.FileName);
            GenerateBarcode(filePath, spec.Encode, spec.Text);
            imagePaths.Add(filePath);
        }

        // Combine the individual barcode images into one mixed image
        string mixedPath = Path.Combine(tempFolder, "mixed.png");
        CombineImages(imagePaths, mixedPath);

        // Read the mixed image and validate that each expected symbology is found
        ValidateFoundBarCodes(mixedPath, new List<string> { "Code128", "QR", "DataMatrix", "PDF417" });

        // Cleanup temporary files and folder
        try
        {
            Directory.Delete(tempFolder, true);
        }
        catch
        {
            // Ignored - cleanup failure should not affect program outcome
        }
    }

    /// <summary>
    /// Generates a barcode image using the specified encoding type and text.
    /// </summary>
    /// <param name="path">File path where the image will be saved.</param>
    /// <param name="encodeType">Barcode symbology to encode.</param>
    /// <param name="codeText">Text to encode in the barcode.</param>
    static void GenerateBarcode(string path, BaseEncodeType encodeType, string codeText)
    {
        using (var generator = new BarcodeGenerator(encodeType, codeText))
        {
            // Common visual parameters
            generator.Parameters.Barcode.XDimension.Pixels = 4f;
            generator.Parameters.Barcode.BarHeight.Pixels = 50f;

            // Save the generated barcode as PNG
            generator.Save(path, BarCodeImageFormat.Png);
        }
    }

    /// <summary>
    /// Combines multiple barcode images vertically with spacing into a single image.
    /// </summary>
    /// <param name="imagePaths">List of file paths to individual barcode images.</param>
    /// <param name="outputPath">File path for the combined image.</param>
    static void CombineImages(List<string> imagePaths, string outputPath)
    {
        var bitmaps = new List<Bitmap>();
        int maxWidth = 0;
        int totalHeight = 0;
        int spacing = 10; // pixels between images

        // Load each image, clone it, and compute layout dimensions
        foreach (var imgPath in imagePaths)
        {
            using (var bmp = new Bitmap(imgPath))
            {
                var clone = new Bitmap(bmp.Width, bmp.Height);
                using (var g = Graphics.FromImage(clone))
                {
                    g.DrawImage(bmp, 0, 0, bmp.Width, bmp.Height);
                }
                bitmaps.Add(clone);
                if (bmp.Width > maxWidth) maxWidth = bmp.Width;
                totalHeight += bmp.Height;
            }
        }

        // Add spacing to total height
        totalHeight += spacing * (bitmaps.Count - 1);

        // Create the combined bitmap and draw each cloned image
        using (var combined = new Bitmap(maxWidth, totalHeight))
        {
            using (var graphics = Graphics.FromImage(combined))
            {
                graphics.Clear(Color.White);
                int yOffset = 0;
                foreach (var bmp in bitmaps)
                {
                    graphics.DrawImage(bmp, 0, yOffset, bmp.Width, bmp.Height);
                    yOffset += bmp.Height + spacing;
                }
            }

            // Save the combined image as PNG
            combined.Save(outputPath, ImageFormat.Png);
        }

        // Dispose all cloned bitmaps
        foreach (var bmp in bitmaps)
        {
            bmp.Dispose();
        }
    }

    /// <summary>
    /// Reads a barcode image, extracts all detected symbologies, and reports whether each expected type was found.
    /// </summary>
    /// <param name="imagePath">Path to the image containing one or more barcodes.</param>
    /// <param name="expectedTypes">List of symbology names that should be detected.</param>
    static void ValidateFoundBarCodes(string imagePath, List<string> expectedTypes)
    {
        if (!File.Exists(imagePath))
        {
            Console.WriteLine($"Image file not found: {imagePath}");
            return;
        }

        // Initialize the reader to decode all supported barcode types
        using (var reader = new BarCodeReader(imagePath, DecodeType.AllSupportedTypes))
        {
            reader.ReadBarCodes();

            Console.WriteLine($"FoundCount: {reader.FoundCount}");
            var foundTypes = new HashSet<string>(reader.FoundBarCodes.Select(r => r.CodeTypeName));

            // Report presence/absence for each expected symbology
            foreach (var expected in expectedTypes)
            {
                bool present = foundTypes.Contains(expected);
                Console.WriteLine($"{expected}: {(present ? "Found" : "Missing")}");
            }
        }
    }
}