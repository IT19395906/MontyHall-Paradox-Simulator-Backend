using System;

public class Result
{
    public int NoOfWins { get; set; }
    public int NoOfLosses { get; set; }

    public double WinRate => Math.Round((double)NoOfWins / (NoOfWins + NoOfLosses) * 100, 2);
}