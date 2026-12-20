// Title: Read QR barcode with low-quality settings and save results
// Description: Demonstrates reading a generated QR barcode image using BarCodeReader with minimal X-dimension and low quality settings, then writing the decoded information to a text file.
// Category-Description: This example belongs to the Aspose.BarCode reading operations collection. It showcases the BarCodeReader class, its QualitySettings properties (XDimension, MinimalXDimension, BarcodeQuality), and typical scenarios where developers need to balance decoding speed and accuracy, such as batch processing of low‑resolution images. Use cases include quick validation of barcodes in large datasets or environments with limited resources.
/// Prompt: Read a supplied PNG barcode with BarCodeReader, set read.QualitySettings.XDimension = XDimensionMode.UseMinimalXDimension, set read.QualitySettings.MinimalXDimension = 1, read.QualitySettings.BarcodeQuality = BarcodeQualityMode.Low, call ReadBarCodes(), save results to output.txt.
/// Tags: qr, barcode, reading, lowquality, xdimension, output, textfile, aspose.barcode, barcodereader

using System;
using System.IO;
using System.Text;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Demonstrates generating a QR barcode, reading it with specific quality settings,
/// and writing the decoded results to a text file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates a barcode, reads it using low-quality
    /// settings, and saves the decoding results.
    /// </summary>
    static void Main()
    {
        // --------------------------------------------------------------------
        // Prepare temporary working directory and file paths
        // --------------------------------------------------------------------
        string tempDir = Path.Combine(Path.GetTempPath(), "AsposeBarcodeDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempDir);
        string barcodePath = Path.Combine(tempDir, "sample.png");
        string outputPath = Path.Combine(tempDir, "output.txt");

        // --------------------------------------------------------------------
        // Generate a sample QR barcode image and save it as PNG
        // --------------------------------------------------------------------
        using (var generator = new BarcodeGenerator(EncodeTypes.QR, "Sample"))
        {
            generator.Save(barcodePath, BarCodeImageFormat.Png);
        }

        // --------------------------------------------------------------------
        // Verify that the barcode image was created successfully
        // --------------------------------------------------------------------
        if (!File.Exists(barcodePath))
        {
            Console.WriteLine("Failed to create barcode image.");
            return;
        }

        // --------------------------------------------------------------------
        // Read the barcode using BarCodeReader with customized quality settings
        // --------------------------------------------------------------------
        using (var reader = new BarCodeReader(barcodePath, DecodeType.AllSupportedTypes))
        {
            // Use minimal X-dimension to speed up processing
            reader.QualitySettings.XDimension = XDimensionMode.UseMinimalXDimension;
            // Set the minimal X-dimension value (in pixels)
            reader.QualitySettings.MinimalXDimension = 1;
            // Lower the overall barcode quality for faster reads
            reader.QualitySettings.BarcodeQuality = BarcodeQualityMode.Low;

            // Perform the barcode reading operation
            BarCodeResult[] results = reader.ReadBarCodes();

            // ----------------------------------------------------------------
            // Build a textual report of the decoding results
            // ----------------------------------------------------------------
            var sb = new StringBuilder();
            sb.AppendLine($"Barcodes read: {results.Length}");
            foreach (var result in results)
            {
                sb.AppendLine($"{result.CodeTypeName}:{result.CodeText}");
            }

            // Write the report to the output text file
            File.WriteAllText(outputPath, sb.ToString());
        }

        // --------------------------------------------------------------------
        // Inform the user where the result file is located
        // --------------------------------------------------------------------
        Console.WriteLine($"Results written to: {outputPath}");
    }
}