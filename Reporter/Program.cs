using System.CommandLine;

namespace Reporter;

internal class Program
{
    static int Main(string[] args)
    {
        Option<DateOnly?> startDateOption = Options.StartDateOption;
        Option<DateOnly?> endDateOption = Options.EndDateOption;
        //Option<IEnumerable<string>?> headersOption = Options.HeadersOption;

        RootCommand rootCommand = new("An app to create a work report.")
        {
            Options = { startDateOption, endDateOption, /*headersOption*/ },
        };

        rootCommand.SetAction(async parseReslt =>
        {
            try
            {
                var startDate = parseReslt.GetRequiredValue(startDateOption);
                var endDate = parseReslt.GetRequiredValue(endDateOption);
                //var headers = parseReslt.GetRequiredValue(headersOption);

                await Generator.Generate(startDate!.Value, endDate!.Value);
                
                return 0;
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
                return -1;
            }
        });

        return rootCommand.Parse(args).Invoke();
    }
}
