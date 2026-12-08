// Title: Generate PowerShell Module for Aspose.BarCode Barcode Creation
// Description: Creates a PowerShell script module that wraps Aspose.BarCode .NET barcode generation methods, enabling quick barcode creation from PowerShell scripts.
// Category-Description: This example belongs to the Aspose.BarCode generation category, demonstrating how to use the BarcodeGenerator, EncodeTypes, and BarCodeImageFormat classes to produce barcodes programmatically. Typical use cases include automating barcode creation in scripts, integrating barcode output into CI pipelines, or providing reusable PowerShell cmdlets for end‑users. Developers often need to expose .NET barcode APIs to scripting environments for rapid prototyping and deployment.
/// Prompt: Provide a PowerShell module that wraps .NET barcode generation methods for quick scripting use.
/// Tags: barcode, symbology, generation, powershell, aspose.barcode, module, png, encodetypes

using System;
using System.IO;
using System.Reflection;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates how to generate a PowerShell module that encapsulates Aspose.BarCode
/// functionality, allowing users to create barcodes directly from PowerShell scripts.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that creates the PowerShell module file and verifies its existence.
    /// </summary>
    static void Main()
    {
        // Define the full path for the PowerShell module file (BarcodeModule.psm1) in the current directory.
        string modulePath = Path.Combine(Directory.GetCurrentDirectory(), "BarcodeModule.psm1");

        // If a module file already exists at the target location, inform the user that it will be overwritten.
        if (File.Exists(modulePath))
        {
            Console.WriteLine($"Existing module file found at {modulePath}, it will be overwritten.");
        }

        // Write the PowerShell module content to the file.
        using (var writer = new StreamWriter(modulePath, false))
        {
            writer.WriteLine("# PowerShell module for barcode generation using Aspose.BarCode");
            writer.WriteLine("function New-Barcode {");
            writer.WriteLine("    param(");
            writer.WriteLine("        [Parameter(Mandatory=$true)][string]$Symbology,");
            writer.WriteLine("        [Parameter(Mandatory=$true)][string]$CodeText,");
            writer.WriteLine("        [Parameter(Mandatory=$true)][string]$OutputPath");
            writer.WriteLine("    )");
            writer.WriteLine("    # Resolve symbology name to BaseEncodeType via reflection");
            writer.WriteLine("    $field = [Aspose.BarCode.Generation.EncodeTypes].GetField($Symbology);");
            writer.WriteLine("    if ($null -eq $field) {");
            writer.WriteLine("        Write-Error \"Unknown symbology: $Symbology\";");
            writer.WriteLine("        return;");
            writer.WriteLine("    }");
            writer.WriteLine("    $encodeType = $field.GetValue($null);");
            writer.WriteLine("    # Create the barcode generator");
            writer.WriteLine("    $generator = New-Object Aspose.BarCode.Generation.BarcodeGenerator($encodeType, $CodeText);");
            writer.WriteLine("    # Save the barcode as PNG");
            writer.WriteLine("    $generator.Save($OutputPath, [Aspose.BarCode.Generation.BarCodeImageFormat]::Png);");
            writer.WriteLine("}");
        }

        // Inform the user where the module was created.
        Console.WriteLine($"PowerShell module created at: {modulePath}");

        // Verify that the module file now exists and report the result.
        if (File.Exists(modulePath))
        {
            Console.WriteLine("Module file verification succeeded.");
        }
        else
        {
            Console.WriteLine("Failed to create the module file.");
        }
    }
}