// Title: Generate Han Xin barcode in ECI mode with Greek characters
// Description: Demonstrates creating a Han Xin 2D barcode using ECI mode with ISO‑8859‑7 encoding for Greek text and saving it as a BMP image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to configure Han Xin symbology, set ECI encoding, and export the barcode to a bitmap. It showcases key classes such as BarcodeGenerator, EncodeTypes, HanXinEncodeMode, and ECIEncodings, which developers commonly use when producing high‑density 2D barcodes for multilingual applications.
// Prompt: Generate a Han Xin barcode in ECI mode with ISO_8859_7 encoding for Greek characters and save BMP.
// Tags: hanxin, eci, iso_8859_7, greek, bmp, barcode generation, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Demonstrates generating a Han Xin barcode with ECI encoding for Greek characters and saving it as a BMP file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates the barcode, configures ECI mode, and writes the image to disk.
    /// </summary>
    static void Main(string[] args)
    {
        // Determine output file path in the current directory
        string outputFile = Path.Combine(Directory.GetCurrentDirectory(), "HanXin_ECI.bmp");
        // Text to encode – Greek uppercase letters
        string codeText = "ΑΒΓΔΕ";

        // Initialize the barcode generator for Han Xin symbology with the specified text
        using (var generator = new BarcodeGenerator(EncodeTypes.HanXin, codeText))
        {
            // Set the Han Xin encode mode to ECI (Extended Channel Interpretation)
            generator.Parameters.Barcode.HanXin.EncodeMode = HanXinEncodeMode.ECI;
            // Specify the ISO‑8859‑7 encoding for Greek characters
            generator.Parameters.Barcode.HanXin.ECIEncoding = ECIEncodings.ISO_8859_7;

            // Generate the barcode image as a bitmap
            using (Bitmap bitmap = generator.GenerateBarCodeImage())
            {
                // Save the bitmap to a BMP file
                bitmap.Save(outputFile, ImageFormat.Bmp);
            }
        }

        // Inform the user where the file was saved
        Console.WriteLine($"Han Xin barcode saved to: {outputFile}");
    }
}