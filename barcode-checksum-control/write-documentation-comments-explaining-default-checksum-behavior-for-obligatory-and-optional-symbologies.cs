// Title: Demonstrate Default Checksum Settings for Barcode Symbologies
// Description: This example shows how Aspose.BarCode sets the default checksum behavior for symbologies where the checksum is mandatory versus optional.
// Category-Description: This sample belongs to the Aspose.BarCode generation category, illustrating the default state of the IsChecksumEnabled property for different barcode symbologies. It highlights the use of BarcodeGenerator, EncodeTypes, and BarcodeParameters classes, which developers commonly employ when creating barcodes with or without checksum digits. Ideal for developers needing to understand default checksum handling across obligatory and optional symbologies.
// Prompt: Write documentation comments explaining default checksum behavior for obligatory and optional symbologies.
// Tags: barcode, symbology, checksum, default, optional, obligatory, aspose.barcode, generation, console

using System;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

namespace ChecksumDocumentation
{
    /// <summary>
    /// Provides methods to demonstrate default checksum behavior for barcode symbologies.
    /// </summary>
    public static class ChecksumDemo
    {
        /// <summary>
        /// Shows the default checksum setting for a symbology with an obligatory checksum.
        /// For such symbologies the <see cref="BarcodeParameters.IsChecksumEnabled"/> property
        /// is set to <see cref="EnableChecksum.Yes"/> by default, meaning the library always
        /// generates the checksum digit.
        /// </summary>
        public static void ShowObligatoryChecksum()
        {
            // Create a generator for Code128, which requires a checksum.
            using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "ABC123"))
            {
                // Retrieve the default checksum setting.
                var defaultSetting = generator.Parameters.Barcode.IsChecksumEnabled;
                Console.WriteLine($"Obligatory (Code128) default IsChecksumEnabled: {defaultSetting}");
            }
        }

        /// <summary>
        /// Shows the default checksum setting for a symbology with an optional checksum.
        /// For these symbologies the <see cref="BarcodeParameters.IsChecksumEnabled"/> property
        /// defaults to <see cref="EnableChecksum.No"/>, so no checksum digit is added unless
        /// the property is explicitly set to <see cref="EnableChecksum.Yes"/>.
        /// </summary>
        public static void ShowOptionalChecksum()
        {
            // Create a generator for Code39, which has an optional checksum.
            using (var generator = new BarcodeGenerator(EncodeTypes.Code39, "CODE39"))
            {
                // Retrieve the default checksum setting.
                var defaultSetting = generator.Parameters.Barcode.IsChecksumEnabled;
                Console.WriteLine($"Optional (Code39) default IsChecksumEnabled: {defaultSetting}");
            }
        }
    }

    /// <summary>
    /// Entry point class for the checksum demonstration application.
    /// </summary>
    class Program
    {
        /// <summary>
        /// Executes the checksum demonstration methods.
        /// </summary>
        static void Main()
        {
            // Display default checksum behavior for an obligatory symbology.
            ChecksumDemo.ShowObligatoryChecksum();

            // Display default checksum behavior for an optional symbology.
            ChecksumDemo.ShowOptionalChecksum();
        }
    }
}