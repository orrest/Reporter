using System.CommandLine;

namespace Reporter;

internal class Options
{
    public static Option<DateOnly?> StartDateOption = new("--start-date")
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
            var parsed = DateOnly.TryParse(dateParam, out var date);
            if (!parsed)
            {
                dateParamResult.AddError("The start date is not a valid date");
                return null;
            }
            return date;
        },
    };

    public static Option<DateOnly?> EndDateOption = new("--end-date")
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
            var parsed = DateOnly.TryParse(dateParam, out var date);
            if (!parsed)
            {
                dateParamResult.AddError("The end date is not a valid date");
                return null;
            }

            return date;
        }
    };

    public static Option<IEnumerable<string>?> HeadersOption = new("--headers")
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
}
