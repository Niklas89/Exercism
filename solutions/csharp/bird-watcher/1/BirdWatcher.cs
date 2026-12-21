class BirdCount
{
    private int[] birdsPerDay;

    public BirdCount(int[] birdsPerDay)
    {
        this.birdsPerDay = birdsPerDay;
    }

    public static int[] LastWeek()
    {
        return new int[] { 0, 2, 5, 3, 7, 8, 4 };
    }

    public int Today()
    {
        if(birdsPerDay.Length > 0)
        {
            return birdsPerDay[birdsPerDay.Length - 1];
        }

        return 0;
    }

    public void IncrementTodaysCount()
    {
        if (birdsPerDay.Length > 0)
        {
            birdsPerDay[birdsPerDay.Length - 1]++;
        }
    }

    public bool HasDayWithoutBirds()
    {
        foreach (var birds in birdsPerDay)
        {
            if(birds == 0){
                return true;
            }
        }

        return false;
    }

    public int CountForFirstDays(int numberOfDays)
    {
        int numberOfBirds = 0;
        for(int i = 0; i < numberOfDays; i++)
        {
            numberOfBirds += birdsPerDay[i];
        }

        return numberOfBirds;
    }

    public int BusyDays()
    {
        int count = 0;
        foreach (var birds in birdsPerDay)
        {
            if(birds >= 5){
                ++count;
            }
        }

        return count;
    }
}
