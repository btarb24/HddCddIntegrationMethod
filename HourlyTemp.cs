namespace HddCddIntegrationMethod
{
  internal class HourlyTemp
  {
    public DateTime Time { get; set; }

    public double Temp { get; set; }

    public bool OriginalTempMissing { get; }

    public bool HasTemp => Temp != double.MinValue;

    public double HeatingDegrees { get; private set; }
    public double CoolingDegrees { get; private set; }

    public HourlyTemp(DateTime time, double temp)
    {
      if (time.Minute == 59 && time.Second == 59)
        time = time.AddSeconds(1);

      Time = time;
      Temp = Math.Round(temp, 2);
      OriginalTempMissing = Temp == double.MinValue;
    }

    public void Compute(int heatingGoal, int coolingGoal)
    {
      if (Temp < heatingGoal)
        HeatingDegrees = Math.Round(heatingGoal - Temp, 2);
      else if (Temp > coolingGoal)
        CoolingDegrees = Math.Round(Temp - coolingGoal, 2);
    }

    public override string ToString()
    {
      return $"{Time}_{Temp}";
    }
  }
}