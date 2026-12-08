// Title: Generate QR Code with ISO‑8859‑2 ECI Encoding and Save as JPEG
// Description: Demonstrates creating a QR Code barcode that uses ECI encoding for ISO‑8859‑2 characters and exporting the image as a JPEG file.
// Category-Description: Examples of barcode generation using Aspose.BarCode, focusing on QR Code creation with advanced encoding options. Shows how to configure QR encode mode, set ECI character sets, adjust image resolution, and export to common image formats using BarcodeGenerator, QREncodeMode, and BarCodeImageFormat. Useful for developers needing to produce QR codes with non‑ASCII data for international applications.
// Prompt: Generate a QR Code barcode with ECI encoding for ISO‑8859‑2 characters and export as JPEG.
// Tags: qr code, eci encoding, iso-8859-2, jpeg, barcode generation, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing.Imaging;

/// <summary>
/// Demonstrates generating a QR Code with ISO‑8859‑2 (Latin‑2) ECI encoding and saving it as a JPEG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates the barcode, configures ECI encoding, and writes the output file.
    /// </summary>
    static void Main()
    {
        // Sample text containing characters from ISO‑8859‑2 (Latin‑2) encoding
        string codeText = "ĄĆĘŁŃÓŚŹŻ";

        // Determine the full output file path in the current working directory
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "qr_iso_8859_2.jpg");

        // Ensure the target directory exists before attempting to save the image
        string outputDir = Path.GetDirectoryName(outputPath);
        if (!Directory.Exists(outputDir))
        {
            Directory.CreateDirectory(outputDir);
        }

        // Initialize the barcode generator for QR Code with the specified text
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.QR, codeText))
        {
            // Configure QR Code to use ECI (Extended Channel Interpretation) mode
            generator.Parameters.Barcode.QR.EncodeMode = QREncodeMode.ECI;

            // Specify the ECI encoding to ISO‑8859‑2 (Latin‑2)
            generator.Parameters.Barcode.QR.ECIEncoding = ECIEncodings.ISO_8859_2;

            // Optional: lower resolution to reduce JPEG file size
            generator.Parameters.Resolution = 72f;
            generator.Parameters.UseAntiAlias = false;

            // Save the generated barcode as a JPEG image
            generator.Save(outputPath, BarCodeImageFormat.Jpeg);
        }

        // Inform the user where the QR Code image has been saved
        Console.WriteLine($"QR Code saved to: {outputPath}");
    }
}