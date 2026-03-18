$ErrorActionPreference = "Stop"

$outputPath = Join-Path $PSScriptRoot "Experiment6_DrawToBitmap_Presentation.pptx"
$imgPath = Join-Path $PSScriptRoot "Resources\image1.png"

function Set-TextStyle {
    param(
        $TextRange,
        [string]$FontName = "Calibri",
        [int]$Size = 24,
        [int]$Bold = 0,
        [int]$Color = 0x1F1F1F
    )
    $TextRange.Font.Name = $FontName
    $TextRange.Font.Size = $Size
    $TextRange.Font.Bold = $Bold
    $TextRange.Font.Color.RGB = $Color
}

function Add-Title {
    param($Slide, [string]$Text)
    $shape = $Slide.Shapes.AddTextbox(1, 36, 18, 660, 36)
    $shape.TextFrame.TextRange.Text = $Text
    Set-TextStyle $shape.TextFrame.TextRange "Calibri" 28 1 0x7A1E1E
}

function Add-Bullets {
    param(
        $Slide,
        [string[]]$Lines,
        [double]$Left = 52,
        [double]$Top = 78,
        [double]$Width = 620,
        [double]$Height = 350,
        [int]$Size = 22
    )
    $shape = $Slide.Shapes.AddTextbox(1, $Left, $Top, $Width, $Height)
    $shape.TextFrame.WordWrap = -1
    $shape.TextFrame.MarginLeft = 6
    $shape.TextFrame.MarginRight = 6
    $shape.TextFrame.MarginTop = 4
    $shape.TextFrame.MarginBottom = 4
    $shape.TextFrame.TextRange.Text = ($Lines -join "`r`n")
    Set-TextStyle $shape.TextFrame.TextRange "Calibri" $Size 0 0x222222

    for ($i = 1; $i -le $Lines.Count; $i++) {
        $p = $shape.TextFrame.TextRange.Paragraphs($i)
        $p.ParagraphFormat.Bullet.Visible = -1
        $p.ParagraphFormat.Bullet.Character = 8226
        $p.ParagraphFormat.SpaceAfter = 6
    }
}

function Add-CodeBox {
    param(
        $Slide,
        [string]$Code,
        [double]$Left = 52,
        [double]$Top = 92,
        [double]$Width = 620,
        [double]$Height = 300
    )
    $rect = $Slide.Shapes.AddShape(1, $Left, $Top, $Width, $Height)
    $rect.Fill.ForeColor.RGB = 0xF4F1EA
    $rect.Line.ForeColor.RGB = 0xC8B89D
    $rect.Line.Weight = 1.2

    $shape = $Slide.Shapes.AddTextbox(1, $Left + 12, $Top + 10, $Width - 24, $Height - 20)
    $shape.TextFrame.WordWrap = -1
    $shape.TextFrame.TextRange.Text = $Code
    Set-TextStyle $shape.TextFrame.TextRange "Consolas" 16 0 0x2B2B2B
}

function Add-NoteBox {
    param(
        $Slide,
        [string]$Text,
        [double]$Left,
        [double]$Top,
        [double]$Width,
        [double]$Height
    )
    $rect = $Slide.Shapes.AddShape(1, $Left, $Top, $Width, $Height)
    $rect.Fill.ForeColor.RGB = 0xE8F1F8
    $rect.Line.ForeColor.RGB = 0xA4C3DA
    $rect.Line.Weight = 1

    $shape = $Slide.Shapes.AddTextbox(1, $Left + 10, $Top + 8, $Width - 20, $Height - 16)
    $shape.TextFrame.WordWrap = -1
    $shape.TextFrame.TextRange.Text = $Text
    Set-TextStyle $shape.TextFrame.TextRange "Calibri" 18 0 0x1E425E
}

$pp = New-Object -ComObject PowerPoint.Application
$pp.Visible = -1
$presentation = $pp.Presentations.Add()
$presentation.PageSetup.SlideSize = 1

try {
    $layoutBlank = 12

    $slide = $presentation.Slides.Add(1, $layoutBlank)
    $slide.FollowMasterBackground = 0
    $slide.Background.Fill.ForeColor.RGB = 0xF7F4EF
    Add-Title $slide "Experiment 6: DrawToBitmap Screenshot Function"
    $sub = $slide.Shapes.AddTextbox(1, 38, 78, 620, 90)
    $sub.TextFrame.TextRange.Text = "Topic: how the waveform chart is saved as an image`r`nFocus: WinForms Control.DrawToBitmap"
    Set-TextStyle $sub.TextFrame.TextRange "Calibri" 24 0 0x333333
    Add-NoteBox $slide "This part focuses on result saving, not on the hardware driver details." 40 300 430 54
    if (Test-Path $imgPath) {
        $slide.Shapes.AddPicture($imgPath, 0, -1, 500, 140, 220, 180) | Out-Null
    }

    $slide = $presentation.Slides.Add(2, $layoutBlank)
    $slide.Background.Fill.ForeColor.RGB = 0xFCFAF7
    Add-Title $slide "1. Where This Function Sits In The Program"
    Add-Bullets $slide @(
        "The program outputs an excitation signal through DDS.",
        "Then it acquires experiment data through AI channels.",
        "The acquired data is plotted on the easyChartX control.",
        "After the user clicks Save, the current easyChartX view is exported as an image."
    ) 52 90 620 250 22
    Add-NoteBox $slide "Flow: DDS output -> AI acquisition -> easyChartX display -> DrawToBitmap save" 52 360 620 56

    $slide = $presentation.Slides.Add(3, $layoutBlank)
    $slide.Background.Fill.ForeColor.RGB = 0xFCFAF7
    Add-Title $slide "2. Save Entry Point"
    $code1 = @"
private void saveButton_Click(object sender, EventArgs e)
{
    if (string.IsNullOrEmpty(pathTextBox.Text)) return;
    if (!System.IO.Directory.Exists(pathTextBox.Text)) return;
    Save();
}

private void Save()
{
    SaveAsImage(easyChartX, $"{pathTextBox.Text}\chart.png");
}
"@
    Add-CodeBox $slide $code1 52 92 620 240
    Add-NoteBox $slide "This layer checks the save path and selects the target control: easyChartX." 52 354 620 66

    $slide = $presentation.Slides.Add(4, $layoutBlank)
    $slide.Background.Fill.ForeColor.RGB = 0xFCFAF7
    Add-Title $slide "3. Core DrawToBitmap Implementation"
    $code2 = @"
private void SaveAsImage(Control control, string filePath)
{
    using (Bitmap bitmap = new Bitmap(control.Width, control.Height))
    {
        control.DrawToBitmap(
            bitmap,
            new Rectangle(0, 0, control.Width, control.Height));

        bitmap.Save(filePath, System.Drawing.Imaging.ImageFormat.Png);
    }
}
"@
    Add-CodeBox $slide $code2 52 92 620 250
    Add-Bullets $slide @(
        "Create a Bitmap with the same size as the control.",
        "Draw the current control content onto that Bitmap.",
        "Save the result as a PNG file."
    ) 52 360 620 110 20

    $slide = $presentation.Slides.Add(5, $layoutBlank)
    $slide.Background.Fill.ForeColor.RGB = 0xFCFAF7
    Add-Title $slide "4. Why This Is A Control Screenshot"
    Add-Bullets $slide @(
        "The method takes a Control parameter, not a screen or a window handle.",
        "The actual target passed in is easyChartX, so the saved content is the chart itself.",
        "This is not PrintScreen and not a third-party screenshot tool.",
        "The result is chart.png, which is suitable for reports and slides."
    ) 52 92 620 250 22
    Add-NoteBox $slide "Target: chart control. Result: image file. Purpose: preserve experiment results." 52 364 620 62

    $slide = $presentation.Slides.Add(6, $layoutBlank)
    $slide.Background.Fill.ForeColor.RGB = 0xF7F4EF
    Add-Title $slide "5. Conclusion"
    Add-Bullets $slide @(
        "The screenshot function in Experiment 6 is already implemented.",
        "The implementation clearly uses the WinForms DrawToBitmap method.",
        "This module is responsible for result saving and presentation.",
        "AI and DDS produce and collect data; DrawToBitmap turns the displayed result into an image."
    ) 52 100 620 240 24
    Add-NoteBox $slide "In one sentence: the program shows the waveform on a control, then saves that control view as PNG." 52 360 620 60

    if (Test-Path $outputPath) {
        Remove-Item $outputPath -Force
    }
    $presentation.SaveAs($outputPath)
}
finally {
    $presentation.Close()
    $pp.Quit()
    [System.Runtime.Interopservices.Marshal]::ReleaseComObject($presentation) | Out-Null
    [System.Runtime.Interopservices.Marshal]::ReleaseComObject($pp) | Out-Null
    [GC]::Collect()
    [GC]::WaitForPendingFinalizers()
}

Write-Output "PPT generated: $outputPath"
