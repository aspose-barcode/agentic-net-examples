// Title: Generate PowerShell Barcode Function Writer
// Description: Demonstrates how to create a PowerShell script that wraps Aspose.BarCode to generate a barcode image and save it to a user‑specified file path.
// Category-Description: This example belongs to the Aspose.BarCode generation category, showcasing the use of BarcodeGenerator, EncodeTypes, and BarCodeImageFormat classes. It illustrates a typical scenario where developers need to expose barcode creation functionality to PowerShell scripts for automation or integration purposes. The pattern is common in DevOps pipelines, custom tooling, and administrative scripts that require on‑the‑fly barcode image production.
// Prompt: Create a PowerShell function that wraps barcode generation and writes output image to specified file path.
// Tags: barcode, symbology, generation, powershell, image, png, aspose.barcode

using System;
using System.IO;

/// <summary>
/// Writes a PowerShell function script that generates barcodes using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that creates the PowerShell script file and reports its location.
    /// </summary>
    static void Main()
    {
        // Build the full path for the PowerShell script in the current working directory.
        string scriptPath = Path.Combine(Directory.GetCurrentDirectory(), "GenerateBarcode.ps1");

        // Generate the PowerShell function content and write it to the file.
        WritePowerShellFunction(scriptPath);

        // Inform the user where the script was saved.
        Console.WriteLine($"PowerShell function written to: {scriptPath}");
    }

    /// <summary>
    /// Generates the PowerShell function source code and writes it to the specified file.
    /// </summary>
    /// <param name="filePath">The full file path where the PowerShell script will be saved.</param>
    static void WritePowerShellFunction(string filePath)
    {
        // PowerShell function definition that accepts symbology, code text, and output path.
        string psFunction = @"function Generate-Barcode {
    param(
        [Parameter(Mandatory=$true)][string]$Symbology,
        [Parameter(Mandatory=$true)][string]$CodeText,
        [Parameter(Mandatory=$true)][string]$OutputPath
    )
    # Resolve symbology name to BaseEncodeType using reflection
    $field = [Aspose.BarCode.Generation.EncodeTypes].GetField($Symbology)
    if ($null -eq $field) {
        Write-Error ""Unknown symbology: $Symbology""
        return
    }
    $encodeType = $field.GetValue($null)
    $generator = New-Object Aspose.BarCode.Generation.BarcodeGenerator($encodeType, $CodeText)
    try {
        $generator.Save($OutputPath, [Aspose.BarCode.Generation.BarCodeImageFormat]::Png)
    }
    finally {
        $generator.Dispose()
    }
}";

        // Write the function text to the target file, overwriting any existing content.
        using (StreamWriter writer = new StreamWriter(filePath, false))
        {
            writer.Write(psFunction);
        }
    }
}