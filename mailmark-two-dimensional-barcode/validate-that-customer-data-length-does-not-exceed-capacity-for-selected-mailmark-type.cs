// Title: Validate Mailmark 2D Customer Content Length
// Description: Demonstrates how to verify that the customer data fits within the capacity of a selected Mailmark 2D type before generating the barcode.
// Category-Description: This example belongs to the Aspose.BarCode Mailmark family, illustrating the use of Mailmark2DCodetext and ComplexBarcodeGenerator to create Mailmark 2D barcodes. It shows how to validate input data against type‑specific capacity limits, a common requirement when integrating postal services. Developers working with Mailmark symbology often need to ensure payload size compliance before barcode generation.
// Prompt: Validate that customer data length does not exceed capacity for the selected Mailmark type.
// Tags: mailmark, validation, png, complexbarcode, generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.ComplexBarcode;
using Aspose.BarCode.Generation;
using Aspose.Drawing.Imaging;

/// <summary>
/// Example program that validates customer content length for a selected Mailmark 2D type
/// and generates the corresponding barcode image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // ------------------------------------------------------------
        // Define sample data and the Mailmark type to be used.
        // ------------------------------------------------------------
        Mailmark2DType selectedType = Mailmark2DType.Type_9;
        string customerContent = "CUSTOM DATA";

        // ------------------------------------------------------------
        // Determine the maximum allowed customer content length for the chosen type.
        // ------------------------------------------------------------
        int maxLength = GetMaxCustomerContentLength(selectedType);

        // ------------------------------------------------------------
        // Validate that the provided customer content does not exceed the capacity.
        // ------------------------------------------------------------
        if (customerContent.Length > maxLength)
        {
            Console.WriteLine($"Error: Customer content length ({customerContent.Length}) exceeds capacity ({maxLength}) for Mailmark type {selectedType}.");
            return;
        }

        // ------------------------------------------------------------
        // Build the Mailmark2DCodetext object with required fields.
        // ------------------------------------------------------------
        var mailmark2D = new Mailmark2DCodetext
        {
            UPUCountryID = "JGB ",
            InformationTypeID = "0",
            VersionID = "1",
            Class = "1",
            SupplyChainID = 123,
            ItemID = 1234,
            DestinationPostCodeAndDPS = "EF61AH8T ",
            DataMatrixType = selectedType,
            CustomerContent = customerContent
        };

        // ------------------------------------------------------------
        // Generate the barcode image and save it as PNG.
        // ------------------------------------------------------------
        string outputPath = Path.Combine(Path.GetTempPath(), "Mailmark2D.png");
        using (var generator = new ComplexBarcodeGenerator(mailmark2D))
        {
            generator.Parameters.Barcode.XDimension.Pixels = 4;
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        Console.WriteLine($"Mailmark 2D barcode generated successfully at: {outputPath}");
    }

    /// <summary>
    /// Returns the maximum number of characters allowed in the CustomerContent field for a given Mailmark2DType.
    /// </summary>
    /// <param name="type">The Mailmark 2D type.</param>
    /// <returns>Maximum allowed length of customer content.</returns>
    static int GetMaxCustomerContentLength(Mailmark2DType type)
    {
        // Approximate capacities based on DataMatrix size
        switch (type)
        {
            case Mailmark2DType.Type_7:
                return 7;
            case Mailmark2DType.Type_9:
                return 9;
            case Mailmark2DType.Type_29:
                return 29;
            default:
                throw new ArgumentOutOfRangeException(nameof(type), $"Unsupported Mailmark2DType: {type}");
        }
    }
}