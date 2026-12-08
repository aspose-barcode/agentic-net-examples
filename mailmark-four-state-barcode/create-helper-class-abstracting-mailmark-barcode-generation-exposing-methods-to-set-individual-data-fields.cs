// Title: Mailmark Barcode Generation Helper Example
// Description: Demonstrates how to generate 4‑State and 2‑D Mailmark barcodes using Aspose.BarCode helper classes.
// Category-Description: This example belongs to the Aspose.BarCode complex barcode generation category, showcasing the use of MailmarkCodetext and Mailmark2DCodetext with ComplexBarcodeGenerator. It illustrates typical scenarios such as setting individual data fields, configuring barcode dimensions, and saving the output as PNG images—common tasks for developers integrating postal barcode solutions.
// Prompt: Create a helper class abstracting Mailmark barcode generation, exposing methods to set individual data fields.
// Tags: mailmark, barcode, generation, complexbarcode, aspnet, csharp, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.ComplexBarcode;

/// <summary>
/// Helper class for creating 4‑State Mailmark barcodes.
/// Provides methods to set each component of the Mailmark codetext and to generate the barcode image.
/// </summary>
class Mailmark4StateHelper
{
    // Underlying Mailmark codetext object that holds all field values.
    private readonly MailmarkCodetext _code = new MailmarkCodetext();

    /// <summary>Sets the format identifier.</summary>
    public void SetFormat(int format)
    {
        _code.Format = format;
    }

    /// <summary>Sets the version identifier.</summary>
    public void SetVersionID(int versionId)
    {
        _code.VersionID = versionId;
    }

    /// <summary>Sets the class value.</summary>
    public void SetClass(string classValue)
    {
        _code.Class = classValue;
    }

    /// <summary>Sets the supply‑chain identifier.</summary>
    public void SetSupplyChainID(int supplyChainId)
    {
        _code.SupplychainID = supplyChainId;
    }

    /// <summary>Sets the item identifier.</summary>
    public void SetItemID(int itemId)
    {
        _code.ItemID = itemId;
    }

    /// <summary>Sets the destination postcode plus DPS.</summary>
    public void SetDestinationPostCodePlusDPS(string value)
    {
        _code.DestinationPostCodePlusDPS = value;
    }

    /// <summary>
    /// Generates the barcode image and saves it to the specified path.
    /// </summary>
    /// <param name="outputPath">Full file path where the PNG image will be saved.</param>
    public void Generate(string outputPath)
    {
        // Use ComplexBarcodeGenerator with the prepared codetext.
        using (var generator = new ComplexBarcodeGenerator(_code))
        {
            // Set X‑dimension (module size) to 4 pixels for better readability.
            generator.Parameters.Barcode.XDimension.Pixels = 4;
            // Save the generated barcode as a PNG file.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }
    }
}

/// <summary>
/// Helper class for creating 2‑D Mailmark barcodes (DataMatrix).
/// Exposes setters for each codetext component and handles image generation.
/// </summary>
class Mailmark2DHelper
{
    // Underlying Mailmark 2‑D codetext object.
    private readonly Mailmark2DCodetext _code = new Mailmark2DCodetext();

    public void SetUPUCountryID(string value)
    {
        _code.UPUCountryID = value;
    }

    public void SetInformationTypeID(string value)
    {
        _code.InformationTypeID = value;
    }

    public void SetVersionID(string value)
    {
        _code.VersionID = value;
    }

    public void SetClass(string value)
    {
        _code.Class = value;
    }

    public void SetSupplyChainID(int value)
    {
        _code.SupplyChainID = value;
    }

    public void SetItemID(int value)
    {
        _code.ItemID = value;
    }

    public void SetDestinationPostCodeAndDPS(string value)
    {
        _code.DestinationPostCodeAndDPS = value;
    }

    public void SetRTSFlag(string value)
    {
        _code.RTSFlag = value;
    }

    public void SetReturnToSenderPostCode(string value)
    {
        _code.ReturnToSenderPostCode = value;
    }

    public void SetCustomerContent(string value)
    {
        _code.CustomerContent = value;
    }

    public void SetDataMatrixType(Mailmark2DType type)
    {
        _code.DataMatrixType = type;
    }

    /// <summary>
    /// Generates the 2‑D Mailmark barcode image and saves it to the specified path.
    /// </summary>
    /// <param name="outputPath">Full file path where the PNG image will be saved.</param>
    public void Generate(string outputPath)
    {
        // Use ComplexBarcodeGenerator with the prepared 2‑D codetext.
        using (var generator = new ComplexBarcodeGenerator(_code))
        {
            // Configure module size.
            generator.Parameters.Barcode.XDimension.Pixels = 4;
            // Save as PNG.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }
    }
}

/// <summary>
/// Demonstrates usage of Mailmark4StateHelper and Mailmark2DHelper to create barcode images.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates sample Mailmark barcodes and writes their locations to the console.
    /// </summary>
    static void Main()
    {
        // Create a temporary directory for output files.
        string outputDir = Path.Combine(Path.GetTempPath(), "MailmarkDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(outputDir);

        // -------------------- Generate Mailmark 4‑State barcode --------------------
        var helper4 = new Mailmark4StateHelper();
        helper4.SetFormat(4);
        helper4.SetVersionID(1);
        helper4.SetClass("0");
        helper4.SetSupplyChainID(384224);
        helper4.SetItemID(16563762);
        helper4.SetDestinationPostCodePlusDPS("EF61AH8T ");
        string path4 = Path.Combine(outputDir, "Mailmark4State.png");
        helper4.Generate(path4);
        Console.WriteLine("Mailmark 4‑State barcode saved to: " + path4);

        // -------------------- Generate Mailmark 2‑D barcode (Type 7) --------------------
        var helper2 = new Mailmark2DHelper();
        helper2.SetUPUCountryID("JGB ");
        helper2.SetInformationTypeID("0");
        helper2.SetVersionID("1");
        helper2.SetClass("1");
        helper2.SetSupplyChainID(123);
        helper2.SetItemID(1234);
        helper2.SetDestinationPostCodeAndDPS(" QWE2 ");
        helper2.SetRTSFlag("0");
        helper2.SetReturnToSenderPostCode(" QWE2 ");
        helper2.SetCustomerContent("CUST01");
        helper2.SetDataMatrixType(Mailmark2DType.Type_7);
        string path2 = Path.Combine(outputDir, "Mailmark2D_Type7.png");
        helper2.Generate(path2);
        Console.WriteLine("Mailmark 2‑D barcode saved to: " + path2);
    }
}