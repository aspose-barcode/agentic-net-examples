// Title: Generate Data Matrix barcode with Unicode using DataMatrixExtCodetextBuilder
// Description: Creates a Data Matrix barcode that includes Unicode characters via ECI encoding and saves it as a PNG image.
// Category-Description: This example demonstrates how to use Aspose.BarCode to generate Data Matrix barcodes with extended mode and ECI encoding. It showcases the BarcodeGenerator, DataMatrixExtCodetextBuilder, and related encoding settings, which are commonly needed when embedding Unicode or other non‑ASCII data in barcodes. Developers looking for barcode generation patterns, especially for international text support, will find this snippet useful.
// Prompt: Generate a Data Matrix barcode using DataMatrixExtCodetextBuilder to include ECI encoding for Unicode characters, and save as PNG. Use DataMatrixEncodeMode.Extended with the constructed codetext.
// Tags: data matrix, eci encoding, unicode, png, aspose.barcode, barcode generation, extended mode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a Data Matrix barcode that contains Unicode characters
/// by using <see cref="DataMatrixExtCodetextBuilder"/> with ECI encoding, then saving
/// the result as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Builds an extended codetext, configures the
    /// barcode generator for Data Matrix extended mode, and writes the image to disk.
    /// </summary>
    static void Main()
    {
        // Output file name for the generated barcode image
        string outputPath = "DataMatrixExtended.png";

        // Build extended codetext that mixes Unicode (with ECI) and plain text
        var builder = new DataMatrixExtCodetextBuilder();
        // Add Unicode characters "犬Right狗" using UTF‑8 ECI encoding
        builder.AddECICodetext(ECIEncodings.UTF8, "犬Right狗");
        // Append plain ASCII text
        builder.AddPlainCodetext("Sample");

        // Retrieve the combined extended codetext string
        string extendedCodetext = builder.GetExtendedCodetext();

        // Create a barcode generator for Data Matrix using the extended codetext
        using (var generator = new BarcodeGenerator(EncodeTypes.DataMatrix, extendedCodetext))
        {
            // Set the Data Matrix encode mode to Extended to support the mixed codetext
            generator.Parameters.Barcode.DataMatrix.EncodeMode = DataMatrixEncodeMode.Extended;
            // Ensure the generator uses UTF‑8 ECI encoding for the Unicode segment
            generator.Parameters.Barcode.DataMatrix.ECIEncoding = ECIEncodings.UTF8;

            // Save the generated barcode as a PNG image
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the file was saved
        Console.WriteLine($"Data Matrix barcode saved to {Path.GetFullPath(outputPath)}");
    }
}