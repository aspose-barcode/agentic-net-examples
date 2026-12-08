// Title: Read BMP Code128 barcode, calculate symbol quality, and save metrics
// Description: Demonstrates how to read a Code128 barcode from a BMP image, enable symbol quality calculation, and write the quality metrics to a text file.
// Category-Description: This example belongs to the Aspose.BarCode reading and quality assessment category. It showcases the BarCodeReader class, QualitySettings, and how to extract IsoSymbolQuality and ReadingQuality values. Typical use cases include validating barcode scan quality in manufacturing or logistics applications where developers need to programmatically assess symbol integrity.
// Prompt: Read a BMP Code128 barcode, calculate symbol quality, and save quality metrics to a file. Enable CalculateSymbolQuality and persist the available IsoSymbolQuality values.
// Tags: barcode, code128, reading, quality, isosymbolquality, bmp, aspose.barcode, barcodereader, qualitysettings

using System;
using System.IO;
using System.Reflection;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;

/// <summary>
/// Example program that reads a BMP Code128 barcode, calculates symbol quality,
/// and writes the quality metrics to a text file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates a sample barcode image if missing,
    /// reads the barcode with quality calculation enabled, and saves the results.
    /// </summary>
    static void Main()
    {
        // Prepare a temporary BMP image containing a Code128 barcode
        string imagePath = Path.Combine(Path.GetTempPath(), "sample_code128.bmp");
        if (!File.Exists(imagePath))
        {
            // Generate the barcode image only when it does not already exist
            using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "Sample123"))
            {
                generator.Save(imagePath, BarCodeImageFormat.Bmp);
            }
        }

        // Verify that the image was created successfully
        if (!File.Exists(imagePath))
        {
            Console.WriteLine("Barcode image not found.");
            return;
        }

        // Set up a reader configured for Code128 decoding
        BaseDecodeType decodeType = DecodeType.Code128;
        using (var reader = new BarCodeReader(imagePath, decodeType))
        {
            // Enable CalculateSymbolQuality via reflection if the property exists
            PropertyInfo calcProp = reader.QualitySettings.GetType()
                .GetProperty("CalculateSymbolQuality", BindingFlags.Public | BindingFlags.Instance);
            if (calcProp != null && calcProp.CanWrite)
            {
                calcProp.SetValue(reader.QualitySettings, true);
            }

            // Perform barcode detection
            BarCodeResult[] results = reader.ReadBarCodes();

            // Define the output file for quality metrics
            string outputPath = Path.Combine(Path.GetTempPath(), "barcode_quality.txt");
            using (var writer = new StreamWriter(outputPath, false))
            {
                writer.WriteLine($"Image: {imagePath}");
                writer.WriteLine($"Barcodes detected: {results.Length}");

                // Iterate through each detected barcode and record its details
                foreach (var result in results)
                {
                    writer.WriteLine($"CodeText: {result.CodeText}");
                    writer.WriteLine($"Symbology: {result.CodeTypeName}");

                    // Retrieve IsoSymbolQuality via reflection (may not be present in all API versions)
                    PropertyInfo isoProp = result.GetType()
                        .GetProperty("IsoSymbolQuality", BindingFlags.Public | BindingFlags.Instance);
                    if (isoProp != null)
                    {
                        object isoValue = isoProp.GetValue(result);
                        writer.WriteLine($"IsoSymbolQuality: {isoValue}");
                    }
                    else
                    {
                        writer.WriteLine("IsoSymbolQuality: not available in this API version");
                    }

                    // Record the reading quality directly available on the result object
                    writer.WriteLine($"ReadingQuality: {result.ReadingQuality}");
                    writer.WriteLine();
                }
            }

            Console.WriteLine($"Quality metrics saved to: {outputPath}");
        }
    }
}