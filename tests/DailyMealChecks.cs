using NovaIsland.Services;

internal static class DailyMealChecks
{
    internal static async Task Run(Action<bool, string> assert)
    {
        assert(DailyMealMenus.GetSchool(new DateOnly(2026, 11, 2))?.Lunch?.Contains("BARBEKÜ") == true,
            "Keep the previous university month available in the calendar");
        assert(DailyMealMenus.GetSchool(new DateOnly(2026, 12, 1))?.Lunch?.Contains("HAMBURGER") == true,
            "Load the December university menu at the month boundary");
        assert(DailyMealMenus.GetSchool(new DateOnly(2027, 1, 1)) is null,
            "Do not reuse December meals for an unpublished month");
        for (int number = 1; number <= 31; number++)
        {
            var day = new DateOnly(2026, 12, number);
            var school = DailyMealMenus.GetSchool(day);
            assert(school?.Dinner?.Split(" · ").Length == 4,
                $"University dinner has four dishes on {day:yyyy-MM-dd}");
            bool weekday = day.DayOfWeek is not DayOfWeek.Saturday and not DayOfWeek.Sunday;
            assert(weekday ? school?.Lunch?.Split(" · ").Length == 4 : school?.Lunch is null,
                $"University lunch follows the published service days on {day:yyyy-MM-dd}");
            using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(1));
            var dorm = await DailyMealMenus.GetDormAsync(day, timeout.Token);
            assert(dorm.Breakfast is { Length: >= 4 } && dorm.Dinner is { Length: >= 4 },
                $"Both Ankara dorm meals are available without a network request on {day:yyyy-MM-dd}");
        }
        using var cancelled = new CancellationTokenSource();
        cancelled.Cancel();
        try
        {
            await DailyMealMenus.GetDormAsync(new DateOnly(2026, 12, 1), cancelled.Token);
            assert(false, "A cancelled menu selection must remain cancelled");
        }
        catch (OperationCanceledException)
        {
            assert(true, "Respect cancellation when changing the selected date");
        }
    }
}
