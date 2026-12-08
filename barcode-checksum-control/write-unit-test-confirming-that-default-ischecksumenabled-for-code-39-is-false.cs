// Title: Verify default checksum setting for Code 39 barcode
// Description: Demonstrates checking the default IsChecksumEnabled property for a Code 39 barcode using Aspose.BarCode. The test confirms that the checksum is disabled by default.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, focusing on barcode symbology configuration. It shows how to inspect default generation parameters such as checksum settings using the BarcodeGenerator and its Parameters.Barcode API. Developers often need to verify or modify default settings when creating barcodes for inventory, shipping, or tracking systems.
// Prompt: Write a unit test confirming that the default IsChecksumEnabled for Code 39 is false.
// Tags: code39, checksum, barcode, generation, aspose.barcode, default-settings, unit-test

using System;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates verifying the default checksum setting for a Code 39 barcode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that creates a BarcodeGenerator for Code 39, checks the default checksum flag,
    /// and writes the result to the console.
    /// </summary>
    static void Main()
    {
        // Initialize a barcode generator for Code 39 with sample data "TEST"
        using (var generator = new BarcodeGenerator(EncodeTypes.Code39, "TEST"))
        {
            // Retrieve the current checksum setting from the generator parameters
            var checksumSetting = generator.Parameters.Barcode.IsChecksumEnabled;

            // Determine whether the default is disabled (EnableChecksum.No)
            bool isDefaultNo = checksumSetting == EnableChecksum.No;

            // Output the test result
            if (isDefaultNo)
            {
                Console.WriteLine("PASSED: Default IsChecksumEnabled for Code39 is No.");
            }
            else
            {
                Console.WriteLine($"FAILED: Default IsChecksumEnabled for Code39 is {checksumSetting}.");
            }
        }
    }
}