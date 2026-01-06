// See https://aka.ms/new-console-template for more information

using HddCddIntegrationMethod;

var lines = File.ReadAllLines(@"C:\Users\btarb\Downloads\Porch temp-data-2026-01-06 11_09_22.csv");
var startTime = DateTime.Parse("2025-10-18 10:00:00Z").ToLocalTime().Date;
var endTime = DateTime.Parse("2025-11-17 10:00:00Z").ToLocalTime().Date;

var days = GetDays();
var entries = ReadData();
OrganizeTempData();
OutputResult(showDebug: true);
Console.ReadLine();


List<HourlyTemp> ReadData()
{
  var result = new List<HourlyTemp>();

  foreach (var line in lines)
  {
    if (line.Contains("Time") || string.IsNullOrWhiteSpace(line))
      continue;

    var split = line.Split(',');
    var time = DateTime.Parse(split[0] + "Z").ToLocalTime();
    time = time.AddHours(-1); //shift back 1h to align with expectations
    var avgTemp = double.MinValue;

    if (!string.IsNullOrEmpty(split[1]))
      avgTemp = double.Parse(split[1].Replace(" °F", ""));

    result.Add(new HourlyTemp(time, avgTemp));
  }

  return result;
}

void OrganizeTempData()
{
  for (int i = 0; i < entries.Count; i++)
  {
    var entry = entries[i];

    if (entry.Time < startTime || entry.Time.Date > endTime.Date)
      continue;

    if (entry.Temp == double.MinValue)
    {
      var prior = GetPriorValue(i);
      var next = GetNextValue(i);
      entry.Temp = (prior + next) / 2;
    }

    if (entry.Temp == double.MinValue)
      continue;

    var key = entry.Time.ToShortDateString();
    if (days.ContainsKey(key))
      days[key].Hours.Add(entry);
  }
}

void OutputResult(bool showDebug)
{
  Console.WriteLine($"{"Date",10}{"HDD",7}{"CDD",7}{"HoursMissing",14}");
  foreach (var day in days.Values)
  {
    if (day.Hours.Count < 24)
    {
      Console.WriteLine($"{day.Date,10} only {day.Hours.Count} hours");
    }
    else if (day.Hours.Count > 24)
    {
      Console.WriteLine($"{day.Date,10} too many hours, {day.Hours.Count}");
    }
    else
    {
      day.Compute();
      Console.WriteLine($"{day.Date,10}{day.HDD,7}{day.CDD,7}{day.Hours.Count(h => h.OriginalTempMissing),14}");
    }

    if (showDebug)
    {
      Console.WriteLine($"    {"time",23}{"temp",6}{"HD",7}{"CD",7}{"Original",9}");
      foreach (var hour in day.Hours)
        Console.WriteLine($"    {hour.Time,23}{hour.Temp,6}{hour.HeatingDegrees,7}{hour.CoolingDegrees,7}{!hour.OriginalTempMissing,9}");
      Console.WriteLine();
    }
  }

  Console.WriteLine();
  Console.WriteLine("TOTALS");
  var hddTotal = Math.Round(days.Values.Sum(d => d.HDD), 2);
  var cddTotal = Math.Round(days.Values.Sum(d => d.CDD), 2);
  Console.WriteLine($"{days.Count,10}{hddTotal,10}{cddTotal,10}");
}

double GetPriorValue(int index)
{
  for (int i = index-1; i >= 0; i--)
  {
    var entry = entries[i];
    if (entry.HasTemp)
      return entry.Temp;
  }

  //didn't find one going back, we should just use the value going forward
  return GetNextValue(index);
}

double GetNextValue(int index)
{
  for (int i = index+1; i < entries.Count; i++)
  {
    var entry = entries[i];
    if (entry.HasTemp)
      return entry.Temp;
  }

  //didn't find one going forward, we should just use the value going backward
  return GetPriorValue(index);
}

Dictionary<string, Day> GetDays()
{
  var days = new Dictionary<string, Day>();
  var next = startTime.Date;
  while (next <= endTime)
  {
    var day = new Day(next);
    days.Add(day.Date, new Day(next));
    next = next.AddDays(1);
  }

  return days;
}