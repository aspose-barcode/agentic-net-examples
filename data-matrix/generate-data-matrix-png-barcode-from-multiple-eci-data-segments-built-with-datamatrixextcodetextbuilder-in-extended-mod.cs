// Title: Generate Data Matrix PNG with Extended ECI Segments
// Description: Demonstrates creating a Data Matrix barcode in PNG format using multiple ECI data segments assembled with DataMatrixExtCodetextBuilder in Extended mode.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, focusing on Data Matrix symbology with extended encoding. It showcases the use of DataMatrixExtCodetextBuilder, BarcodeGenerator, and related parameter settings to combine different character sets and encoding modes. Developers needing to embed multilingual or mixed‑mode data in Data Matrix symbols can follow this pattern.
// Prompt: Generate a Data Matrix PNG barcode from multiple ECI data segments built with DataMatrixExtCodetextBuilder in Extended mode.
// Tags: datamatrix, png, eci, extended, barcode generation, aspose.barcode, codetextbuilder

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing.Imaging;

/// <summary>
/// Example program that creates a Data Matrix barcode with extended ECI segments
/// and saves it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Builds an extended codetext, configures the generator,
    /// and writes the resulting barcode image to a temporary folder.
    /// </summary>
    static void Main()
    {
        // Prepare a temporary output directory for the generated image
        string outputDir = Path.Combine(Path.GetTempPath(), "DataMatrixExample");
        Directory.CreateDirectory(outputDir);
        string outputPath = Path.Combine(outputDir, "DataMatrixExtended.png");

        // Build extended codetext containing multiple ECI segments
        DataMatrixExtCodetextBuilder builder = new DataMatrixExtCodetextBuilder();
        // Add UTF‑8 encoded Japanese/Chinese characters
        builder.AddECICodetext(ECIEncodings.UTF8, "犬Right狗");
        // Add UTF‑8 encoded C40 mode segment
        builder.AddECICodetextWithEncodeMode(ECIEncodings.UTF8, DataMatrixEncodeMode.C40, "ABCDE");
        // Add plain (no ECI) segment
        builder.AddPlainCodetext("test");
        // Add Text mode segment
        builder.AddCodetextWithEncodeMode(DataMatrixEncodeMode.Text, "abcde");

        // Retrieve the combined extended codetext string
        string extendedCodetext = builder.GetExtendedCodetext();

        // Generate the Data Matrix barcode using the extended codetext
        using (var generator = new BarcodeGenerator(EncodeTypes.DataMatrix, extendedCodetext))
        {
            // Set the barcode to use Extended encoding mode
            generator.Parameters.Barcode.DataMatrix.EncodeMode = DataMatrixEncodeMode.Extended;
            // Specify the default ECI encoding (UTF‑8) for the barcode
            generator.Parameters.Barcode.DataMatrix.ECIEncoding = ECIEncodings.UTF8;
            // Define the module size (X‑dimension) in points
            generator.Parameters.Barcode.XDimension.Point = 2f;
            // Save the barcode as a PNG image
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the image was saved
        Console.WriteLine($"Data Matrix barcode saved to: {outputPath}");
    }
}