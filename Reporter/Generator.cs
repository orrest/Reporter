using NPOI.XSSF.UserModel;
using Reporter.Models;

namespace Reporter;

internal class Generator
{
    public static async Task Generate(DateOnly startDate, DateOnly endDate)
    {
        var projectId = InputProjectInfo();

        var workdays = await GetWorkdays(startDate, endDate);
        var records = InputRecords(workdays);

        var file = WriteToExcel(projectId, records);

        Console.WriteLine($"Output excel file: {file.FullName}");
    }

    private static string InputProjectInfo()
    {
        Console.WriteLine("Input project id:");
        var projectId = Console.ReadLine();
        while (string.IsNullOrEmpty(projectId))
        {
            Console.WriteLine("Project id cannot be empty. Please input again:");
            projectId = Console.ReadLine();
        }

        return projectId;
    }

    /// <summary>
    /// Fixed format...
    /// </summary>
    /// <param name="projectId"></param>
    /// <returns></returns>
    /// <param name="records"></param>
    private static FileInfo WriteToExcel(string projectId, IEnumerable<Record> records)
    {
        var firstDate = records.First().DateInfo.Date.ToString("yyyyMMdd");
        var lastDate = records.Last().DateInfo.Date.ToString("yyyyMMdd");

        var name = $"{firstDate}-{lastDate}";
        var workbook = new XSSFWorkbook();
        var sheet = workbook.CreateSheet(name);

        var rowNumber = 0;
        foreach (var record in records)
        {
            var row = sheet.CreateRow(rowNumber++);
            row.CreateCell(0).SetCellValue(record.DateInfo.Date.ToString("yyyy/MM/dd"));
            row.CreateCell(1).SetCellValue(projectId);
            row.CreateCell(2).SetCellValue(record.Description);
            row.CreateCell(3).SetCellValue("1天");
        }

        var excelFile = new FileInfo($"{name}.xlsx");

        using var fs = new FileStream(excelFile.FullName, FileMode.Create, FileAccess.Write);
        workbook.Write(fs);

        return excelFile;
    }

    private static List<Record> InputRecords(List<DateInfo> workdays)
    {
        var records = new List<Record>();

        foreach (var workday in workdays)
        {
            Console.WriteLine("---");
            Console.WriteLine($"Please input the details for [{workday.Date}-{workday.Type}-{workday.Note}]:");
            var description = Console.ReadLine();
            while (string.IsNullOrEmpty(description))
            {
                Console.WriteLine("Description cannot be empty. Please input again:");
                description = Console.ReadLine();
            }

            var record = new Record(workday, description);
            records.Add(record);
        }

        return records;
    }

    private static async Task<List<DateInfo>> GetWorkdays(DateOnly startDate, DateOnly endDate)
    {
        var workdays = new List<DateInfo>();
        for (DateOnly d = startDate; d <= endDate; d = d.AddDays(1))
        {
            var holiday = await Holiday.IsHoliday(d);
            Console.WriteLine($"[{d:yyyy-MM-dd}] is holiday: [{holiday.IsHoliday}]");
            if (holiday.IsHoliday)
            {
                continue;
            }

            workdays.Add(holiday);
        }

        Console.WriteLine($"Workdays: {workdays.Count}");

        return workdays;
    }
}
