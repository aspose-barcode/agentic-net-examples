// Title: Checksum Enable Validation for QR Code Symbology
// Description: Demonstrates that enabling checksum on a QR code, which does not support checksums, throws a meaningful exception.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to work with barcode symbologies and their checksum capabilities. It uses the BarcodeGenerator class to configure barcode parameters, attempts an unsupported operation, and shows typical exception handling. Developers dealing with barcode creation often need to validate parameter compatibility for different symbologies.
// Prompt: Test that setting IsChecksumEnabled true for a symbology lacking checksum support throws a meaningful exception.
// Tags: barcode, symbology, checksum, exception, qrcode, aspose.barcode, generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Example program that verifies an exception is thrown when attempting to enable a checksum
/// on a QR code, which does not support checksum calculation.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates a temporary folder, attempts the invalid operation,
    /// handles the expected exception, and cleans up resources.
    /// </summary>
    static void Main()
    {
        // Prepare a temporary directory for any generated files (not required for this test)
        string tempPath = Path.Combine(Path.GetTempPath(), "ChecksumTest_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempPath);

        // Use a symbology that does not support checksum (QR code)
        using (var generator = new BarcodeGenerator(EncodeTypes.QR, "Test"))
        {
            // Attempt to enable checksum, which should raise an exception
            try
            {
                generator.Parameters.Barcode.IsChecksumEnabled = EnableChecksum.Yes;

                // Generate the image to trigger validation logic
                using (var image = generator.GenerateBarCodeImage())
                {
                    // If no exception occurs, optionally save the image
                    string filePath = Path.Combine(tempPath, "qr.png");
                    image.Save(filePath, Aspose.Drawing.Imaging.ImageFormat.Png);
                }

                Console.WriteLine("No exception was thrown when enabling checksum on a QR code.");
            }
            catch (Exception ex)
            {
                // Expected path: display the caught exception message
                Console.WriteLine("Expected exception caught:");
                Console.WriteLine(ex.Message);
            }
        }

        // Clean up the temporary folder; ignore any errors during deletion
        try
        {
            Directory.Delete(tempPath, true);
        }
        catch
        {
            // Suppress cleanup exceptions
        }
    }
}