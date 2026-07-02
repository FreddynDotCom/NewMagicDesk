using NewMagicDesk.Services;
using Spectre.Console;

namespace NewMagicDesk.Utils
{
    public static class ProgressRunner
    {
        public static async Task RunAsync(string title, Func<ProgressContext, Task> work)
        {
            await OperationGuard.RunAsync(async () =>
            {
                await AnsiConsole.Progress()
                    .Columns(new TaskDescriptionColumn(), new ProgressBarColumn(), new PercentageColumn(), new SpinnerColumn())
                    .StartAsync(async ctx => await work(ctx));
            });
        }
    }
}