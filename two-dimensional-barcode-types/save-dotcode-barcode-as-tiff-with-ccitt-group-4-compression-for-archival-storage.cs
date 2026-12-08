// Title: Save DotCode barcode as TIFF with CCITT Group 4 compression
// Description: Demonstrates generating a DotCode barcode and saving it as a TIFF image using CCITT Group 4 compression for archival storage.
// Category-Description: This example belongs to the Aspose.BarCode image generation and export category. It showcases the BarcodeGenerator class to create a DotCode symbology, the Aspose.Drawing Bitmap for image handling, and the use of ImageCodecInfo with EncoderParameters to apply TIFF compression. Developers working with barcode imaging often need to produce high‑density, lossless formats for long‑term storage or printing, and this pattern illustrates the typical workflow.
// Prompt: Save DotCode barcode as TIFF with CCITT Group 4 compression for archival storage.
// Tags: dotcode, barcode generation, tiff, ccitt4, compression, aspose.barcode, aspose.drawing

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Generates a DotCode barcode and saves it as a TIFF file using CCITT Group 4 compression.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates the barcode, configures image compression, and writes the file to a temporary location.
    /// </summary>
    static void Main()
    {
        // Define the output file path in the system's temporary folder.
        string outputPath = Path.Combine(Path.GetTempPath(), "dotcode.tif");

        // Initialize the barcode generator for DotCode symbology with the desired text.
        using (BarcodeGenerator gen = new BarcodeGenerator(EncodeTypes.DotCode, "Aspose"))
        {
            // Optional: adjust the module (dot) size to improve readability.
            gen.Parameters.Barcode.XDimension.Pixels = 10;

            // Generate the barcode image as a Bitmap.
            using (Bitmap bitmap = gen.GenerateBarCodeImage())
            {
                // Locate the TIFF image codec from the installed encoders.
                ImageCodecInfo tiffCodec = Array.Find(
                    ImageCodecInfo.GetImageEncoders(),
                    c => c.FormatID == ImageFormat.Tiff.Guid);

                if (tiffCodec == null)
                {
                    Console.WriteLine("TIFF codec not found.");
                    return;
                }

                // Set up encoder parameters to use CCITT Group 4 compression.
                using (EncoderParameters encoderParams = new EncoderParameters(1))
                {
                    encoderParams.Param[0] = new EncoderParameter(
                        Encoder.Compression,
                        (long)EncoderValue.CompressionCCITT4);

                    // Save the bitmap to the specified path with the chosen codec and compression.
                    bitmap.Save(outputPath, tiffCodec, encoderParams);
                }
            }
        }

        // Inform the user where the file was saved.
        Console.WriteLine($"DotCode barcode saved to {outputPath} with CCITT Group 4 compression.");
    }
}