// Title: Compare barcode detection accuracy between grayscale and color images
// Description: Demonstrates generating barcodes in color and grayscale, then detecting them to compare accuracy across multiple symbologies.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation and recognition category. It showcases the use of BarcodeGenerator for creating images, BarCodeReader for detection, and quality settings for handling complex backgrounds. Developers often need to evaluate detection performance across different image types and symbologies, making this a useful reference for testing and validation scenarios.
// Prompt: Compare barcode detection accuracy between grayscale and full‑color input images across multiple symbologies.
// Tags: barcode, detection, grayscale, color, symbology, qrcode, code128, datamatrix, aztec, pdf417, aspose.barcode, generation, recognition

using System;
using System.IO;
using System.Collections.Generic;
using System.Reflection;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Demonstrates barcode generation in color and grayscale and compares detection accuracy across multiple symbologies.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates barcode images, reads them, and reports detection results.
    /// </summary>
    static void Main()
    {
        // Define the list of symbologies to test
        var symbologyNames = new List<string> { "QR", "Code128", "DataMatrix", "Aztec", "PDF417" };
        var encodeTypes = ResolveEncodeTypes(symbologyNames);

        // Exit if no valid symbologies were resolved
        if (encodeTypes.Count == 0)
        {
            Console.WriteLine("No valid symbologies resolved.");
            return;
        }

        // Create a temporary folder to store generated images
        string tempFolder = Path.Combine(Path.GetTempPath(), "BarcodeCompare_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        // Lists to hold file paths for color and grayscale images
        var colorImages = new List<string>();
        var grayImages = new List<string>();

        // Generate barcode images for each symbology
        foreach (var kvp in encodeTypes)
        {
            string symName = kvp.Key;
            BaseEncodeType encode = kvp.Value;
            string codeText = "Test123";

            // ----- Color image generation -----
            string colorPath = Path.Combine(tempFolder, $"{symName}_color.png");
            using (var generator = new BarcodeGenerator(encode, codeText))
            {
                // Set distinct bar and background colors for the color image
                generator.Parameters.Barcode.BarColor = Aspose.Drawing.Color.Blue;
                generator.Parameters.BackColor = Aspose.Drawing.Color.Yellow;

                using (Bitmap bmp = generator.GenerateBarCodeImage())
                {
                    bmp.Save(colorPath, Aspose.Drawing.Imaging.ImageFormat.Png);
                }
            }
            colorImages.Add(colorPath);

            // ----- Grayscale image generation -----
            string grayPath = Path.Combine(tempFolder, $"{symName}_gray.png");
            using (var generator = new BarcodeGenerator(encode, codeText))
            {
                // Use black bars on white background for grayscale image
                generator.Parameters.Barcode.BarColor = Aspose.Drawing.Color.Black;
                generator.Parameters.BackColor = Aspose.Drawing.Color.White;

                using (Bitmap bmp = generator.GenerateBarCodeImage())
                {
                    bmp.Save(grayPath, Aspose.Drawing.Imaging.ImageFormat.Png);
                }
            }
            grayImages.Add(grayPath);
        }

        // Output header for detection results
        Console.WriteLine("Detection Results:");
        Console.WriteLine();

        // Local helper method to read images and report detection status
        void ProcessImages(List<string> images, string mode)
        {
            foreach (var imgPath in images)
            {
                if (!File.Exists(imgPath))
                {
                    Console.WriteLine($"{mode} - File not found: {imgPath}");
                    continue;
                }

                using (var reader = new BarCodeReader(imgPath, DecodeType.AllSupportedTypes))
                {
                    // Enable complex background handling for color images
                    if (mode == "Color")
                        reader.QualitySettings.ComplexBackground = ComplexBackgroundMode.Enabled;

                    var results = reader.ReadBarCodes();
                    bool success = results.Length > 0 && !string.IsNullOrEmpty(results[0].CodeText);
                    string fileName = Path.GetFileName(imgPath);
                    Console.WriteLine($"{mode} - {fileName}: {(success ? "Detected" : "Not Detected")}");
                }
            }
        }

        // Process grayscale images first, then color images
        ProcessImages(grayImages, "Grayscale");
        ProcessImages(colorImages, "Color");

        // Cleanup temporary files and folder
        try
        {
            Directory.Delete(tempFolder, true);
        }
        catch
        {
            // Ignore any errors during cleanup
        }
    }

    /// <summary>
    /// Resolves a list of symbology names to their corresponding BaseEncodeType instances.
    /// </summary>
    /// <param name="names">List of symbology names (e.g., "QR", "Code128").</param>
    /// <returns>Dictionary mapping symbology name to BaseEncodeType.</returns>
    static Dictionary<string, BaseEncodeType> ResolveEncodeTypes(List<string> names)
    {
        var dict = new Dictionary<string, BaseEncodeType>();
        foreach (var name in names)
        {
            // Use reflection to find the field in EncodeTypes matching the symbology name
            var field = typeof(EncodeTypes).GetField(name);
            if (field != null)
            {
                var encode = field.GetValue(null) as BaseEncodeType;
                if (encode != null)
                    dict[name] = encode;
            }
            else
            {
                Console.WriteLine($"Unknown symbology: {name}");
            }
        }
        return dict;
    }
}