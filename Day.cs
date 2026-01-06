namespace HddCddIntegrationMethod
{
  internal class Day
  {
    public string Date { get; }
    public List<HourlyTemp> Hours { get; } = new List<HourlyTemp>();

    public double HDD { get; private set; }
    public double CDD { get; private set; }

    public Day(DateTime day)
    {
      Date = day.ToShortDateString();
    }

    public void Compute()
    {
      if (Hours.Count != 24)
        throw new InvalidOperationException("not enough hours");

      foreach (var hour in Hours)
        hour.Compute(heatingGoal: 68, coolingGoal: 72);

      HDD = Math.Round(Hours.Sum(h => h.HeatingDegrees / 24), 2);
      CDD = Math.Round(Hours.Sum(h => h.CoolingDegrees / 24), 2);
    }

    private double ComputeHDD(int goalTemp = 68)
    {
      if (Hours.Count != 24)
        throw new InvalidOperationException("not enough hours");

      var result = 0d;
      foreach (var hour in Hours)
      {
        if (goalTemp <= hour.Temp)
          continue;

        result += (goalTemp - hour.Temp) / 24;
      }

      return Math.Round(result, 2);
    }

    private double ComputeCDD(int goalTemp = 72)
    {
      if (Hours.Count != 24)
        throw new InvalidOperationException("not enough hours");

      var result = 0d;
      foreach (var hour in Hours)
      {
        if (goalTemp >= hour.Temp)
          continue;

        result += (hour.Temp - goalTemp) / 24;
      }

      return Math.Round(result, 2);
    }
  }
}
