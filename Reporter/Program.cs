using System.CommandLine;

namespace Reporter;

internal class Program
{
    static int Main(string[] args)
    {
        Option<DateTime?> startDateOption = new("--start-date")
        {
            Description = "The start date of the report.",
            DefaultValueFactory = dateParamResult =>
            {
                if (dateParamResult.Tokens.Count != 1)
                {
                    dateParamResult.AddError("The start date option requires a single argument");
                    return null;
                }

                string dateParam = dateParamResult.Tokens.Single().Value;
                var parsed = DateTime.TryParse(dateParam, out var date);
                if (!parsed)
                {
                    dateParamResult.AddError("The start date is not a valid date");
                    return null;
                }

                return date;
            }
        };

        Option<DateTime?> endDateOption = new("--end-date")
        {
            Description = "The end date of the report.",
            DefaultValueFactory = dateParamResult =>
            {
                if (dateParamResult.Tokens.Count != 1)
                {
                    dateParamResult.AddError("The end date option requires a single argument");
                    return null;
                }

                string dateParam = dateParamResult.Tokens.Single().Value;
                var parsed = DateTime.TryParse(dateParam, out var date);
                if (!parsed)
                {
                    dateParamResult.AddError("The end date is not a valid date");
                    return null;
                }

                return date;
            }
        };

        Option<IEnumerable<string>?> headersOption = new("--headers")
        {
            Description = "The headers of the final excel file.",
            Arity = ArgumentArity.OneOrMore,
            AllowMultipleArgumentsPerToken = true,
            DefaultValueFactory = headersParamResult =>
            {
                if (headersParamResult.Tokens.Count == 0)
                {
                    headersParamResult.AddError("The headers option requires at least one argument");
                    return null;
                }

                return headersParamResult.Tokens.Select(t => t.Value);
            }
        };

        RootCommand rootCommand = new("An app to create a work report.")
        {
            Options = {
                startDateOption,
                endDateOption,
                headersOption
            }
        };

        rootCommand.SetAction(parseReslt =>
        {
            var startDate = parseReslt.GetRequiredValue(startDateOption);
            var endDate = parseReslt.GetRequiredValue(endDateOption);
            var headers = parseReslt.GetRequiredValue(headersOption);

            GenerateReport(startDate!.Value, endDate!.Value, headers!);

            return 0;
        });

        return rootCommand.Parse(args).Invoke();
    }

    private static void GenerateReport(DateTime startDate, DateTime endDate, IEnumerable<string> headers)
    {
        // TODO 
        Console.WriteLine("echo:");
        Console.WriteLine(startDate.ToShortDateString());
        Console.WriteLine(endDate.ToShortDateString());
        Console.WriteLine(string.Join(", ", headers));
    }
}
