using System.Collections.Generic;
using System.IO;
using ClosedXML.Excel;
using Microsoft.AspNetCore.Hosting;
using Moq;
using StMary.Models;
using StMary.Services;
using Xunit;

public class RecurringEmailServiceTests
{
    [Fact]
    public void CreateExcelFile_ShouldCreateExcelFileWithCorrectData()
    {
        // Arrange
        var mockEnvironment = new Mock<IWebHostEnvironment>();
        string tempPath = Path.Combine(Path.GetTempPath(), "ExcelDownloads");
        mockEnvironment.Setup(env => env.WebRootPath).Returns(tempPath);

        if (!Directory.Exists(tempPath))
        {
            Directory.CreateDirectory(tempPath);
        }

        var records = new List<AdmissionFormView>
        {
            new AdmissionFormView
            {
                AdmissionFormId = 1,
                PupilName = "John Doe",
                PupilSurname = "Doe",
                Email = "johndoe@example.com",
                Phone = "1234567890"
            },
            new AdmissionFormView
            {
                AdmissionFormId = 2,
                PupilName = "Jane Smith",
                PupilSurname = "Smith",
                Email = "janesmith@example.com",
                Phone = "0987654321"
            }
        };

        string[] fileName = { Path.Combine(tempPath, "test_admissions.xlsx") };

        // Act
        RecurringEmailService.CreateExcelFile(records, fileName, mockEnvironment.Object);

        // Assert
        Assert.True(File.Exists(fileName[0]), "Excel file was not created.");

        using (var workbook = new XLWorkbook(fileName[0]))
        {
            var worksheet = workbook.Worksheet(1);
            var table = worksheet.Table("Admissions");

            Assert.NotNull(table);
            Assert.Equal("John Doe", table.DataRange.FirstRow().Cell(6).GetValue<string>()); // PupilName
            Assert.Equal("Doe", table.DataRange.FirstRow().Cell(7).GetValue<string>()); // PupilSurname
            Assert.Equal("johndoe@example.com", table.DataRange.FirstRow().Cell(4).GetValue<string>()); // Email
            Assert.Equal("1234567890", table.DataRange.FirstRow().Cell(3).GetValue<string>()); // Phone
        }

        // Cleanup
        File.Delete(fileName[0]);
    }
}
